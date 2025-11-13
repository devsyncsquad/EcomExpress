// src/api/userManagement.ts
import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';
import { getApiBaseUrl } from 'src/utils/api-config';

const baseUrl = getApiBaseUrl();

export const userManagement = createApi({
  reducerPath: 'userManagement',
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
  tagTypes: ['User'], // Add other tag types as needed
  endpoints: (builder) => ({
    // User Management Endpoints
    getUsersList: builder.query<UsersListResponse, void>({
      query: () => 'UserManagement/GetUsersList',
      providesTags: ['User'],
    }),
    getRoleList: builder.query<UsersListResponse, void>({
      query: () => 'UserManagement/GetRoleList',
      providesTags: ['User'],
    }),
    getSubMenuList: builder.query<UsersListResponse, void>({
      query: () => 'UserManagement/GetSubMenuList',
      providesTags: ['User'],
    }),

    // Authentication Endpoint
    loginUser: builder.mutation<LoginResponse, LoginRequest>({
      query: (credentials) => ({
        url: 'Users/authenticate',
        method: 'POST',
        body: credentials,
      }),
    }),

    // Add more endpoints as needed
  }),
});

// Export hooks for usage in components
export const {
  useGetUsersListQuery,
  useLoginUserMutation,
  useGetRoleListQuery,
  useGetSubMenuListQuery,
} = userManagement;

// Types
interface User {
  userId: number;
  firstName: string;
  lastName: string;
  username: string;
  // Add other user properties
}
interface UsersListResponse {
  result: User[];
  message: string;
  success: boolean;
}
interface LoginRequest {
  username: string;
  password: string;
}

interface LoginResponse {
  userId: number;
  firstName: string;
  lastName: string;
  username: string;
  token: string;
}
