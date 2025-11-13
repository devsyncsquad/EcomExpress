import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';
import { getApiBaseUrl } from 'src/utils/api-config';

const baseUrl = getApiBaseUrl();

// Define the interface for the API response

// Image interface
interface Image {
  variant: string;
  link: string;
  height: number;
  width: number;
}

// Original OrderItem interface (matches API response)
export interface OrderItem {
  amazonOrderId: string;
  orderItemId: string;
  asin: string;
  sellerSKU: string;
  title: string;
  quantityOrdered: number;
  quantityShipped: number;
  itemPriceAmount: number | null;
  itemPriceCurrency: string | null;
  itemTaxAmount: number | null;
  promotionDiscountAmount: number | null;
  itemTaxCurrency: string | null;
  promotionDiscountCurrency: string | null;
  promotionDiscountTaxAmount: number | null;
  promotionDiscountTaxCurrency: string | null;
  taxCollectionModel: string | null;
  taxCollectionResponsibleParty: string | null;
  productInfoNumberOfItems: number | null;
  buyerRequestedCancel: boolean | null;
  buyerCancelReason: string | null;
  isGift: boolean;
  conditionId: string;
  conditionSubtypeId: string;
  createdAt: string;
  brand: string;
  itemName: string;
  modelNumber: string;
  manufacturer: string;
  partNumber: string;
  color: string | null;
  size: string | null;
  style: string;
  releaseDate: string | null;
  images: string; // JSON string in original response
}

// Transformed OrderItem interface (with parsed images)
interface TransformedOrderItem extends Omit<OrderItem, 'images'> {
  images: Image[];
}

// API Response interfaces
interface OrderItemsApiResponse {
  result: OrderItem[];
  message: string;
  success: boolean;
  totalRecords: number;
  pageNumber: number;
  pageSize: number;
}

interface TransformedOrderItemsApiResponse extends Omit<OrderItemsApiResponse, 'result'> {
  result: TransformedOrderItem[];
}

interface GetOrderItemsParams {
  amazonOrderId: string;
}

interface OrdersApiResponse {
  result: Order[];
  message: string;
  success: boolean;
  totalRecords: number;
  pageNumber: number;
  pageSize: number;
}

export interface Order {
  orderId: number;
  amazonOrderId: string;
  buyerEmail: string;
  purchaseDate: string;
  earliestDeliveryDate: string;
  earliestShipDate: string;
  latestShipDate: string;
  latestDeliveryDate: string;
  orderStatus: string;
  salesChannel: string;
  fulfillmentChannel: string;
  numberOfItemsShipped: number;
  numberOfItemsUnshipped: number;
  orderType: string;
  isPremiumOrder: boolean;
  isPrime: boolean;
  hasRegulatedItems: boolean;
  isReplacementOrder: boolean;
  isSoldByAB: boolean;
  isISPU: boolean;
  isAccessPointOrder: boolean;
  isBusinessOrder: boolean;
  isGlobalExpressEnabled: boolean;
  marketplaceId: string;
  paymentMethod: string;
  shipServiceLevel: string;
  shipmentServiceLevelCategory: string;
  orderTotalAmount: number;
  orderTotalCurrency: string;
  lastUpdateDate: string;
  shippingState: string;
  shippingCity: string;
  shippingPostalCode: string;
  shippingCountry: string;
  defaultShipFromState: string;
  defaultShipFromCity: string;
  defaultShipFromPostalCode: string;
  defaultShipFromCountry: string;
  hasAutomatedShippingSettings: boolean;
  isCustomize: string;
  totalOrders: number;
  totalShipped: number;
  totalUnshipped: number;
  totalPending: number;
  totalCancelled: number;
}

interface GetOrdersByUserParams {
  userId?: number;
  storeId?: number;
  status?: string;
  startDate?: string;
  endDate?: string;
  recordCount?: number;
  pageNo?: number;
}

// Interface for the extended order items response
export interface ExtendedOrderItem {
  amazonOrderId: string;
  purchaseDate: string;
  orderStatus: string;
  orderType: string;
  marketplaceId: string;
  isCustomize: boolean;
  orderItemId: string;
  asin: string;
  title: string;
  quantityOrdered: number;
  quantityShipped: number;
  conditionId: string;
  orderItemStatus: string;
  assignTo: string;
  createdAt: string;
  numberOfItemsShipped: number;
  numberOfItemsUnshipped: number;
  storeId: number;
  clientId: number;
  channelId: number;
  modelNumber: string;
  color: string;
  size: string;
  style: string;
  assignedToName: string;
  releaseDate: string;
  images: string; // Direct URL string
  buyerName: string;
  orderTotalAmount: number;
  shippingState: string;
  shippingCity: string;
  shippingPostalCode: string;
  shippingCountry: string;
  clientName: string;
  orderCurrency: string;
  earliestDeliveryDate: string;
  earliestShipDate: string;
  latestShipDate: string;
  latestDeliveryDate: string;
}

interface ExtendedOrderItemsApiResponse {
  result: ExtendedOrderItem[];
  message: string;
  success: boolean;
  totalRecords: number;
  pageNumber: number;
  pageSize: number;
}

export const ordersApi = createApi({
  reducerPath: 'ordersApi',
  baseQuery: fetchBaseQuery({
    baseUrl,
  }),
  endpoints: (builder) => ({
    getOrdersList: builder.query<OrdersApiResponse, void>({
      query: () => 'orders/GetOrderslist',
      // No transformResponse - we want the raw API response
    }),

    getOrdersByUser: builder.query<OrdersApiResponse, GetOrdersByUserParams>({
      query: (params) => ({
        url: 'orders/GetOrdersByUserAsync',
        params: {
          userId: params.userId,
          storeId: params.storeId,
          status: params.status,
          startDate: params.startDate,
          endDate: params.endDate,
          recordCount: params.recordCount,
          pageNo: params.pageNo,
        },
      }),
    }),
    getOrderItems: builder.query<TransformedOrderItemsApiResponse, GetOrderItemsParams>({
      query: (params) => ({
        url: 'orders/GetOrdersItemslist',
        params: { amazonorderid: params.amazonOrderId },
      }),
      transformResponse: (response: OrderItemsApiResponse): TransformedOrderItemsApiResponse => {
        // Parse the images JSON string for each item
        const result = response.result.map((item) => ({
          ...item,
          images: item.images ? (JSON.parse(item.images) as Image[]) : [],
        }));
        return {
          ...response,
          result,
        };
      },
    }),
    // New endpoint for GetOrdersItemsByUserAsync
    getOrdersItemsByUser: builder.query<ExtendedOrderItemsApiResponse, GetOrdersByUserParams>({
      query: (params) => ({
        url: 'orders/GetOrdersItemsByUserAsync',
        params: {
          userId: params.userId,
          storeId: params.storeId,
          status: params.status,
          startDate: params.startDate,
          endDate: params.endDate,
          recordCount: params.recordCount,
          pageNo: params.pageNo,
        },
      }),
      // No need for transformResponse since images is already a direct URL string
    }),
    assignOrderItems: builder.mutation({
      query: (payload) => ({
        url: 'orders/AssignOrderItems',
        method: 'POST',
        body: payload,
      }),
    }),
  }),
});

// Export hooks for usage in functional components
export const {
  useGetOrdersListQuery,
  useGetOrdersByUserQuery,
  useGetOrderItemsQuery,
  useGetOrdersItemsByUserQuery,
  useAssignOrderItemsMutation,
} = ordersApi;
