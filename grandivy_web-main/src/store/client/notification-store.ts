import { create } from "zustand";
import { persist } from "zustand/middleware";

interface INotificationStore {
  notificationIds: string[];
  addNotification: (id: string) => void;
  removeNotification: (id: string) => void;
  clearNotifications: () => void;
}

// Define the store with persistence
const useNotificationStore = create<INotificationStore>()(
  persist(
    (set, get) => ({
      notificationIds: [],

      addNotification: (notification) =>
        set({ notificationIds: [...get().notificationIds, notification] }),

      removeNotification: (id) =>
        set({
          notificationIds: get().notificationIds.filter((n) => n !== id),
        }),

      clearNotifications: () => set({ notificationIds: [] }),
    }),
    {
      name: "loto-notificationIds-storage",
    }
  )
);

export default useNotificationStore;
