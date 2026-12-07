#nullable disable
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Rocket.Core.Plugins;
using Rocket.Unturned; // Обязательно для U.Events
using Rocket.Unturned.Player;
using SDG.Unturned;
using UnityEngine;
using Logger = Rocket.Core.Logging.Logger;

namespace ClearPlugin
{
    public class ClearPlugin : RocketPlugin<ClearPluginConfiguration>
    {
        public static ClearPlugin Instance;

        // -----------------------------------------------------------------------
        //  Мост «Ручной выброс → Спавн в мире»
        //  Хранит ссылки на Item-объекты, которые игрок только что выбросил.
        // -----------------------------------------------------------------------
        private readonly ConcurrentDictionary<Item, byte> _pendingManualDrops
            = new ConcurrentDictionary<Item, byte>(ReferenceEqualityComparer.Instance);

        protected override void Load()
        {
            Instance = this;

            ItemManager.onItemDropAdded += OnItemDropAdded;
            ItemManager.onServerSpawningItemDrop += OnServerSpawningItemDrop;
            
            // Подписываем игроков, которые УЖЕ на сервере (например, при reload)
            List<SteamPlayer> clients = Provider.clients;
            for (int i = 0; i < clients.Count; i++)
            {
                if (clients[i]?.player?.inventory != null)
                {
                    // Отписываемся на случай дублей перед подпиской
                    clients[i].player.inventory.onDropItemRequested -= OnDropItemRequested;
                    clients[i].player.inventory.onDropItemRequested += OnDropItemRequested;
                }
            }

            // Подключаем правильные события RocketMod для будущих коннектов
            U.Events.OnPlayerConnected += OnPlayerConnected;
            U.Events.OnPlayerDisconnected += OnPlayerDisconnected;

            Logger.Log(
                "[ClearPlugin] Загружен. Ручные дропы защищены от удаления.",
                System.ConsoleColor.Green);
        }

        protected override void Unload()
        {
            U.Events.OnPlayerConnected -= OnPlayerConnected;
            U.Events.OnPlayerDisconnected -= OnPlayerDisconnected;

            List<SteamPlayer> clients = Provider.clients;
            for (int i = 0; i < clients.Count; i++)
            {
                if (clients[i]?.player?.inventory != null)
                    clients[i].player.inventory.onDropItemRequested -= OnDropItemRequested;
            }

            ItemManager.onItemDropAdded -= OnItemDropAdded;
            ItemManager.onServerSpawningItemDrop -= OnServerSpawningItemDrop;

            _pendingManualDrops.Clear();
            Instance = null;
        }

        // -----------------------------------------------------------------------
        //  Управление подпиской при входе/выходе игрока (RocketMod Events)
        // -----------------------------------------------------------------------
        private void OnPlayerConnected(UnturnedPlayer player)
        {
            if (player?.Player?.inventory == null) return;
            player.Player.inventory.onDropItemRequested += OnDropItemRequested;
        }

        private void OnPlayerDisconnected(UnturnedPlayer player)
        {
            if (player?.Player?.inventory == null) return;
            player.Player.inventory.onDropItemRequested -= OnDropItemRequested;
        }

        // -----------------------------------------------------------------------
        //  ШАГ 1 — Игрок ВРУЧНУЮ выбрасывает предмет из инвентаря
        // -----------------------------------------------------------------------
        private void OnDropItemRequested(
            PlayerInventory inventory,
            Item            item,
            ref bool        shouldAllow)
        {
            if (item == null) return;

            _pendingManualDrops.TryAdd(item, 0);

            if (Configuration.Instance.EnableLogging)
            {
                Logger.Log(
                    $"[ClearPlugin] Шаг1 — ручной дроп ожидает спавна: itemID={item.id}",
                    System.ConsoleColor.Cyan);
            }
        }

        // -----------------------------------------------------------------------
        //  ШАГ 2 — Финальный фильтр перед спавном предмета на земле
        //  Срабатывает ДО того, как появится InteractableItem.
        // -----------------------------------------------------------------------
        private void OnServerSpawningItemDrop(
            Item         item,
            ref Vector3  location,
            ref bool     shouldAllow)
        {
            if (!Level.isLoaded || item == null) return;

            var cfg = Configuration.Instance;
            if (cfg?.ItemsToRemove == null) return;

            // Если ссылка есть в ожидании — это ручной дроп, пропускаем
            if (_pendingManualDrops.ContainsKey(item))
            {
                if (cfg.EnableLogging)
                {
                    Logger.Log(
                        $"[ClearPlugin] Шаг2 — пропущен (ручной дроп): itemID={item.id}",
                        System.ConsoleColor.Green);
                }
                return;
            }

            // Если не ручной дроп — проверяем черный список (смерть или спавн карты)
            if (cfg.ItemsToRemove.Contains(item.id))
            {
                shouldAllow = false;

                if (cfg.EnableLogging)
                {
                    Logger.Log(
                        $"[ClearPlugin] Шаг2 — уничтожен (death-drop/спавн): itemID={item.id}",
                        System.ConsoleColor.Yellow);
                }
            }
        }

        // -----------------------------------------------------------------------
        //  ШАГ 3 — ItemDrop успешно появился в мире (Очистка памяти)
        //  Правильная сигнатура: Transform, InteractableItem
        // -----------------------------------------------------------------------
        private void OnItemDropAdded(Transform model, InteractableItem interactableItem)
        {
            if (interactableItem == null || interactableItem.item == null) return;

            // Как только предмет физически упал на землю, удаляем его из списка ожидания,
            // чтобы словарь _pendingManualDrops не раздувался до бесконечности.
            if (_pendingManualDrops.TryRemove(interactableItem.item, out _))
            {
                if (Configuration.Instance.EnableLogging)
                {
                    Logger.Log(
                        $"[ClearPlugin] Шаг3 — ручной дроп приземлился (очистка кэша): itemID={interactableItem.item.id}",
                        System.ConsoleColor.Cyan);
                }
            }
        }
    }

    // =========================================================================
    //  ReferenceEqualityComparer
    // =========================================================================
    internal sealed class ReferenceEqualityComparer : IEqualityComparer<Item>
    {
        public static readonly ReferenceEqualityComparer Instance
            = new ReferenceEqualityComparer();

        private ReferenceEqualityComparer() { }

        public bool Equals(Item x, Item y)
            => ReferenceEquals(x, y);

        public int GetHashCode(Item obj)
            => RuntimeHelpers.GetHashCode(obj);
    }
}