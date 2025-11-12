// src/store/store.ts
import { configureStore } from '@reduxjs/toolkit';
import { userManagement } from './api/userManagement';
import { storesApi } from './api/storesApi';
import { ordersApi } from './api/orderApi';

export const store = configureStore({
  reducer: {
    [userManagement.reducerPath]: userManagement.reducer,
    [storesApi.reducerPath]: storesApi.reducer,
    [ordersApi.reducerPath]: ordersApi.reducer,
  },
  middleware: (getDefaultMiddleware) =>
    getDefaultMiddleware()
      .concat(userManagement.middleware)
      .concat(storesApi.middleware)
      .concat(ordersApi.middleware),
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
