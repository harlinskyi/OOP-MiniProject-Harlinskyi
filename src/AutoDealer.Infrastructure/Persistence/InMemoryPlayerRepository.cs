using AutoDealer.Application;
using AutoDealer.Domain;
using System.Text.Json;

namespace AutoDealer.Infrastructure.Persistence
{
    public class InMemoryPlayerRepository : IPlayerRepository
    {
        private const int MaxIoRetryAttempts = 3;
        private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(50);

        private readonly Dictionary<Guid, Player> _storage = new();
        private readonly string _filePath;
        private readonly SemaphoreSlim _sync = new(1, 1);

        public InMemoryPlayerRepository(string? filePath = null)
        {
            _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "players.json");
        }

        public Task<Player?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _storage.TryGetValue(id, out var player);
            return Task.FromResult(player);
        }

        public Task<IReadOnlyCollection<Player>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult((IReadOnlyCollection<Player>)_storage.Values.ToList());
        }

        public async Task SaveAsync(Player player, CancellationToken cancellationToken = default)
        {
            _storage[player.Id] = player;
            await PersistAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<Player>> LoadAsync(CancellationToken cancellationToken = default)
        {
            await _sync.WaitAsync(cancellationToken);
            try
            {
                _storage.Clear();
                if (!File.Exists(_filePath))
                {
                    return Array.Empty<Player>();
                }

                var payload = await ExecuteWithIoRetryAsync(async () =>
                {
                    await using var stream = File.OpenRead(_filePath);
                    return await JsonSerializer.DeserializeAsync<List<PlayerDto>>(stream, cancellationToken: cancellationToken);
                }, cancellationToken);

                if (payload == null)
                {
                    return Array.Empty<Player>();
                }

                var players = payload.Select(MapToDomain).ToList();
                foreach (var player in players)
                {
                    _storage[player.Id] = player;
                }

                return players;
            }
            catch (JsonException)
            {
                _storage.Clear();
                return Array.Empty<Player>();
            }
            finally
            {
                _sync.Release();
            }
        }

        private async Task PersistAsync(CancellationToken cancellationToken)
        {
            await _sync.WaitAsync(cancellationToken);
            try
            {
                var directoryPath = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrWhiteSpace(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var payload = _storage.Values.Select(MapToDto).ToList();

                await ExecuteWithIoRetryAsync(async () =>
                {
                    await using var stream = File.Create(_filePath);
                    await JsonSerializer.SerializeAsync(stream, payload, new JsonSerializerOptions { WriteIndented = true }, cancellationToken);
                    return true;
                }, cancellationToken);
            }
            finally
            {
                _sync.Release();
            }
        }

        private static async Task<T> ExecuteWithIoRetryAsync<T>(Func<Task<T>> action, CancellationToken cancellationToken)
        {
            IOException? lastException = null;

            for (var attempt = 1; attempt <= MaxIoRetryAttempts; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    return await action();
                }
                catch (IOException ex) when (attempt < MaxIoRetryAttempts)
                {
                    lastException = ex;
                    await Task.Delay(RetryDelay, cancellationToken);
                }
                catch (UnauthorizedAccessException ex) when (attempt < MaxIoRetryAttempts)
                {
                    lastException = new IOException("Недостатньо прав доступу до файлу.", ex);
                    await Task.Delay(RetryDelay, cancellationToken);
                }
            }

            throw lastException ?? new IOException("Помилка доступу до файлу persistence.");
        }

        private static PlayerDto MapToDto(Player player)
        {
            return new PlayerDto
            {
                Id = player.Id,
                Name = player.Name,
                Balance = player.Balance,
                RacesCompleted = player.RacesCompleted,
                UpgradesCompleted = player.UpgradesCompleted,
                Garage = player.Garage.Select(MapToDto).ToList()
            };
        }

        private static VehicleDto MapToDto(Vehicle vehicle)
        {
            return vehicle switch
            {
                ElectricVehicle ev => new VehicleDto
                {
                    Id = ev.Id,
                    Model = ev.Model,
                    BasePrice = ev.BasePrice,
                    Type = "EV",
                    BatteryStateOfHealth = ev.BatteryStateOfHealth,
                    InstalledParts = ev.InstalledParts.Select(MapToDto).ToList()
                },
                IceVehicle ice => new VehicleDto
                {
                    Id = ice.Id,
                    Model = ice.Model,
                    BasePrice = ice.BasePrice,
                    Type = "ICE",
                    EngineVolumeCc = ice.EngineVolumeCc,
                    InstalledParts = ice.InstalledParts.Select(MapToDto).ToList()
                },
                _ => throw new InvalidOperationException("Непідтримуваний тип авто.")
            };
        }

        private static PartDto MapToDto(Part part)
        {
            return new PartDto
            {
                Name = part.Name,
                Cost = part.Cost,
                ValueMultiplier = part.ValueMultiplier
            };
        }

        private static Player MapToDomain(PlayerDto dto)
        {
            var player = new Player(dto.Name, dto.Balance, dto.Id, dto.RacesCompleted, dto.UpgradesCompleted);
            foreach (var vehicleDto in dto.Garage)
            {
                player.AddVehicleForRestore(CreateVehicleFromDto(vehicleDto));
            }

            return player;
        }

        private static Vehicle CreateVehicleFromDto(VehicleDto dto)
        {
            Vehicle vehicle = dto.Type == "EV"
                ? new ElectricVehicle(dto.Model, dto.BasePrice, dto.BatteryStateOfHealth, dto.Id)
                : new IceVehicle(dto.Model, dto.BasePrice, dto.EngineVolumeCc, dto.Id);

            foreach (var part in dto.InstalledParts.Select(MapToDomain))
            {
                vehicle.InstallPart(part);
            }

            return vehicle;
        }

        private static Part MapToDomain(PartDto dto)
        {
            return new Part(dto.Name, dto.Cost, dto.ValueMultiplier);
        }

        private class PlayerDto
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public decimal Balance { get; set; }
            public int RacesCompleted { get; set; }
            public int UpgradesCompleted { get; set; }
            public List<VehicleDto> Garage { get; set; } = [];
        }

        private class VehicleDto
        {
            public Guid Id { get; set; }
            public string Model { get; set; } = string.Empty;
            public decimal BasePrice { get; set; }
            public string Type { get; set; } = string.Empty;
            public int BatteryStateOfHealth { get; set; }
            public int EngineVolumeCc { get; set; }
            public List<PartDto> InstalledParts { get; set; } = [];
        }

        private class PartDto
        {
            public string Name { get; set; } = string.Empty;
            public decimal Cost { get; set; }
            public decimal ValueMultiplier { get; set; }
        }
    }
}