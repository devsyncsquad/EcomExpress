// src/api/storesApi.ts
import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';
import { getApiBaseUrl } from 'src/utils/api-config';

const baseUrl = getApiBaseUrl();

// Type definitions
export interface Store {
  storeId: number;
  storeName: string;
  sellerId: string;
  marketplace: string;
  accessToken: string;
  refreshToken: string;
  clientId: string;
  clientSecret: string;
  awsAccessKey: string;
  awsSecretKey: string;
  awsRoleArn: string;
  awsRegion: string;
  storeStatus: 'Y' | 'N';
  syncStatus: string;
  lastSync: string;
  createdAt: string;
  updatedAt: string;
}

export interface StoresResponse {
  result: Store[];
  totalStores: number;
}

export const storesApi = createApi({
  reducerPath: 'storesApi',
  baseQuery: fetchBaseQuery({
    baseUrl,
    prepareHeaders: (headers) => {
      const token = localStorage.getItem('userToken');
      if (token) {
        headers.set('Authorization', `Bearer ${token}`);
      }
      return headers;
    },
  }),
  tagTypes: ['Store'],
  endpoints: (builder) => ({
    getStoresList: builder.query<StoresResponse, void>({
      query: () => 'Stores/GetStoreslist',
      providesTags: ['Store'],
    }),

    // Add more store-related endpoints as needed
    getStoreById: builder.query<Store, number>({
      query: (storeId) => `Stores/${storeId}`,
      providesTags: (result, error, id) => [{ type: 'Store', id }],
    }),

    // Example mutation for adding a store
    addStore: builder.mutation<Store, Partial<Store>>({
      query: (body) => ({
        url: 'Stores',
        method: 'POST',
        body,
      }),
      invalidatesTags: ['Store'],
    }),
  }),
});

export const { useGetStoresListQuery, useGetStoreByIdQuery, useAddStoreMutation } = storesApi;
