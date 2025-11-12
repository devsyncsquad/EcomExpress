// import { useState, useCallback, useEffect } from 'react';
// import { GridColDef } from '@mui/x-data-grid';
// import {
//   Box,
//   Dialog,
//   // Grid,
//   DialogContent,
//   DialogContentText,
//   DialogTitle,
//   Chip,
//   IconButton,
//   CardHeader,
//   Card,
//   TextField,
//   MenuItem,
// } from '@mui/material';
// import Grid from '@mui/material/Unstable_Grid2';

// import Table from '@mui/material/Table';
// import Button from '@mui/material/Button';
// import TableBody from '@mui/material/TableBody';
// import Typography from '@mui/material/Typography';
// import TableContainer from '@mui/material/TableContainer';
// import TablePagination from '@mui/material/TablePagination';

// import { _users } from 'src/_mock';
// import { DashboardContent } from 'src/layouts/dashboard';
// import { useAuth } from 'src/contexts/auth-context';
// import { Iconify } from 'src/components/iconify';
// import { Scrollbar } from 'src/components/scrollbar';
// import ReuseableDataGrid from 'src/components/ReuseableDataGrid';
// import { useGetStoresListQuery, type Store } from 'src/store/api/storesApi';
// import { useGetOrdersByUserQuery, useGetOrdersListQuery, type Order } from 'src/store/api/orderApi';
// import { AnalyticsWidgetSummary } from 'src/sections/overview/analytics-widget-summary';
// // import SaveStore from '../SaveStore';
// import CustomizeOrder from '../CustomizeOrder';

// const baseUrl = import.meta.env.VITE_API_BASE_URL;
// // ----------------------------------------------------------------------
// interface StoreRow extends Store {
//   id: number;
// }
// interface orderRow extends Order {
//   id: number;
// }

// interface OrdersFormData {
//   storeId: number;
//   // appId: number;
//   mainMenuDesc: string;
//   startDate: string;
//   status: string;
//   endDate: string;
//   createdOn: string;
//   // createdBy: number;
//   lastUpdatedOn: string;
//   // lastUpdatedBy: number;
// }
// interface Option {
//   value: string;
//   label: string;
// }
// export function OrdersManagement() {
//   const [formData, setFormData] = useState<OrdersFormData>({
//     storeId: 0,
//     // appId: user?.appId || 0,
//     mainMenuDesc: '',
//     startDate: '',
//     status: '',
//     endDate: '',
//     createdOn: new Date().toISOString(),
//     // createdBy: user?.empId || 0,
//     lastUpdatedOn: new Date().toISOString(),
//     // lastUpdatedBy: user?.empId || 0,
//   });
//   const { user } = useAuth();
//   console.log('user', user);
//   const [initialRows, setInitialRows] = useState<orderRow[]>([]);
//   // const [initialData, setInitialData] = useState<StoreRow>(defaultStore);
//   const [initialData, setInitialData] = useState<orderRow | null>(null);

//   const { data: storesData, refetch: refetchStores } = useGetStoresListQuery();
//   const {
//     data: ordersData,
//     error,
//     isLoading,
//     isFetching,
//     refetch: refetchOrders,
//   } = useGetOrdersListQuery();
//   const { data: orderUserData, refetch: refetchOrderUserData } = useGetOrdersByUserQuery({
//     userId: 1,
//     storeId: formData.storeId,
//     status: formData.status,
//     startDate: formData.startDate,
//     endDate: formData.endDate,
//     pageNo: 1,
//     recordCount: 10,
//     // Other parameters as needed
//   });

//   console.log('ordersData', orderUserData);
//   const uniqueOrderStatuses = [...new Set(ordersData?.result?.map((o) => o.orderStatus) || [])];
//   console.log('uniqueOrderStatuses', uniqueOrderStatuses);
//   useEffect(() => {
//     if (ordersData?.result) {
//       setInitialRows(
//         ordersData.result.map((row: any, index: number) => ({
//           id: index,
//           ...row,
//         }))
//       );
//     }
//   }, [ordersData, refetchOrderUserData]);
//   const options: Option[] = [
//     { value: 'Yes', label: 'Yes' },
//     { value: 'No', label: 'No' },
//   ];
//   const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
//     const { name, value: inputValue } = e.target; // Renamed 'value' to 'inputValue'
//     setFormData((prev) => ({ ...prev, [name]: inputValue }));
//   };

//   const [open, setOpen] = useState(false);
//   // const handleClickOpen = () => {
//   //   setOpen(true);
//   // };
//   const handleClickOpen = (data: orderRow) => {
//     // setInitialData(data);
//     setOpen(true);
//     setInitialData(null);
//   };
//   const handleClose = () => {
//     setOpen(false);
//   };
//   // const notFound = !dataFiltered.length && !!filterName;
//   const columns = [
//     {
//       field: 'amazonOrderId',
//       headerName: 'Oder ID',
//       width: 180,
//       // flex: 0.5,
//     },
//     {
//       field: 'orderStatus',
//       headerName: 'Order Status',
//       renderCell: (params: any) => {
//         const isActive = params.value === 'Y';
//         return (
//           <Chip
//             label={params.value}
//             sx={{
//               backgroundColor:
//                 params.value === 'Shipped'
//                   ? 'primary.lighter'
//                   : params.value === 'Pending'
//                     ? 'secondary.lighter'
//                     : params.value === 'Unshipped'
//                       ? 'warning.lighter'
//                       : 'error.lighter',
//               color:
//                 params.value === 'Shipped'
//                   ? 'primary.darker'
//                   : params.value === 'Pending'
//                     ? 'secondary.darker'
//                     : params.value === 'Unshipped'
//                       ? 'warning.darker'
//                       : 'error.darker',
//               fontWeight: 'bold',
//               borderRadius: '8px',
//               height: '24px',
//               fontSize: '0.75rem',
//             }}
//             size="small"
//           />
//         );
//       },
//       width: 150,
//       // flex: 0.5,
//     },
//     {
//       field: 'paymentMethod',
//       headerName: 'Payment Method',
//       // width: 50,
//       // flex: 1,
//     },
//     {
//       field: 'orderType',
//       headerName: 'Order Type',
//       width: 150,
//       // flex: 1,
//     },

//     {
//       field: 'storeStatus',
//       headerName: 'Store Status',
//       // flex: 1,
//       renderCell: (params: any) => {
//         const isActive = params.value === 'Y';
//         return (
//           <Chip
//             label={isActive ? 'Active' : 'Inactive'}
//             sx={{
//               backgroundColor: isActive ? 'rgba(34,197,94,0.1)' : 'rgba(239,68,68,0.1)', // light green / red bg
//               color: isActive ? '#059669' : '#dc2626', // green / red text
//               fontWeight: 'bold',
//               borderRadius: '8px',
//               height: '24px',
//               fontSize: '0.75rem',
//             }}
//             size="small"
//           />
//         );
//       },
//     },
//     {
//       field: 'purchaseDate',
//       headerName: 'Purchase Date',
//       width: 180,
//       renderCell: (params: any) => {
//         const date = new Date(params.value);
//         return date.toLocaleString(); // Formats the date into a readable format
//       },
//     },
//     // {
//     //   field: 'isCustomize',
//     //   headerName: 'Customization',
//     //   renderCell: (params: any) => {
//     //     // const baseUrl = import.meta.env.VITE_API_BASE_URL;
//     //     const imageUrl = params.value ? `${baseUrl}${params.value}` : null;

//     //     if (imageUrl) {
//     //       return (
//     //         <Box
//     //           sx={{
//     //             width: 50,
//     //             height: 50,
//     //             display: 'flex',
//     //             alignItems: 'center',
//     //             justifyContent: 'center',
//     //           }}
//     //         >
//     //           <img
//     //             src={imageUrl}
//     //             alt="Customization"
//     //             style={{
//     //               maxWidth: '100%',
//     //               maxHeight: '100%',
//     //               objectFit: 'contain',
//     //             }}
//     //             onError={(e) => {
//     //               // Fallback if image fails to load
//     //               e.currentTarget.src = '/fallback-image.png';
//     //             }}
//     //           />
//     //         </Box>
//     //       );
//     //     }

//     //     // Display as text if no image
//     //     return 'None';
//     //   },
//     // },

//     {
//       field: 'lastUpdateDate',
//       headerName: 'Last Update Date',
//       width: 180,
//       renderCell: (params: any) => {
//         const date = new Date(params.value);
//         return date.toLocaleString(); // Formats the date into a readable format
//       },
//     },
//   ];

//   return (
//     <DashboardContent>
//       <Box display="flex" alignItems="center" mb={5}>
//         <Typography variant="h4" flexGrow={1}>
//           Orders Management
//         </Typography>
//       </Box>
//       <Grid container rowSpacing={3} columnSpacing={3}>
//         <Grid xs={12} md={3}>
//           <TextField
//             label="Store ID"
//             fullWidth
//             size="small"
//             name="storeId"
//             onChange={handleChange}
//             value={formData.storeId}
//             required
//             select
//           >
//             {storesData?.result.map((option) => (
//               <MenuItem key={option.storeId} value={option.storeId}>
//                 {option.storeName}
//               </MenuItem>
//             ))}
//           </TextField>
//         </Grid>
//         <Grid xs={12} md={3}>
//           <TextField
//             label="Start Date"
//             fullWidth
//             size="small"
//             type="date"
//             InputLabelProps={{ shrink: true }}
//             // InputProps={{ inputProps: { min: new Date().toISOString().split('T')[0] } }}
//             name="startDate"
//             onChange={handleChange}
//             value={formData.startDate}
//             required
//           />
//         </Grid>
//         <Grid xs={12} md={3}>
//           <TextField
//             label="End Date"
//             fullWidth
//             type="date"
//             InputLabelProps={{ shrink: true }}
//             size="small"
//             name="endDate"
//             onChange={handleChange}
//             value={formData.endDate}
//             required
//           />
//         </Grid>
//         <Grid xs={12} md={3}>
//           <TextField
//             fullWidth
//             select
//             label="Status"
//             name="status"
//             value={formData.status}
//             onChange={handleChange}
//             size="small"
//           >
//             {uniqueOrderStatuses?.map((option) => (
//               <MenuItem key={option} value={option}>
//                 {option}
//               </MenuItem>
//             ))}
//           </TextField>
//         </Grid>
//         <Grid xs={12} sm={6} md={2.4}>
//           <AnalyticsWidgetSummary
//             title="Total orders"
//             percent={2.6}
//             total={ordersData?.result?.length || 0}
//             icon={<img alt="icon" src="/assets/icons/glass/ic-glass-bag.svg" />}
//           />
//         </Grid>

//         <Grid xs={12} sm={6} md={2.4}>
//           <AnalyticsWidgetSummary
//             title="Shipped orders"
//             percent={-0.1}
//             total={ordersData?.result?.filter((ar) => ar.orderStatus === 'Shipped').length || 0}
//             color="primary"
//             icon={<img alt="icon" src="/assets/icons/glass/ic-glass-users.svg" />}
//           />
//         </Grid>
//         <Grid xs={12} sm={6} md={2.4}>
//           <AnalyticsWidgetSummary
//             title="Pending orders"
//             percent={-0.1}
//             total={ordersData?.result?.filter((ar) => ar.orderStatus === 'Pending').length || 0}
//             color="secondary"
//             icon={<img alt="icon" src="/assets/icons/glass/ic-glass-users.svg" />}
//           />
//         </Grid>

//         <Grid xs={12} sm={6} md={2.4}>
//           <AnalyticsWidgetSummary
//             title="Undelivered orders"
//             percent={2.8}
//             total={ordersData?.result?.filter((ar) => ar.orderStatus === 'Unshipped').length || 0}
//             color="warning"
//             icon={<img alt="icon" src="/assets/icons/glass/ic-glass-buy.svg" />}
//           />
//         </Grid>

//         <Grid xs={12} sm={6} md={2.4}>
//           <AnalyticsWidgetSummary
//             title="Canceled orders"
//             percent={3.6}
//             total={ordersData?.result?.filter((ar) => ar.orderStatus === 'Canceled').length || 0}
//             color="error"
//             icon={<img alt="icon" src="/assets/icons/glass/ic-glass-message.svg" />}
//           />
//         </Grid>

//         <Grid xs={12} md={12} sx={{ marginTop: 3 }}>
//           <ReuseableDataGrid
//             initialRows={initialRows}
//             iColumns={columns}
//             hideDelete
//             // deleteBy="storeId"
//             // deleteApi={`${baseUrl}/Stores/DeleteStore?storeId=`}
//             refetch={refetchStores}
//             setInitialData={setInitialData}
//             setOpenI={setOpen}
//           />
//         </Grid>
//       </Grid>
//       {/* </Card> */}
//       <Dialog open={open} onClose={handleClose} fullWidth maxWidth="lg">
//         <DialogTitle
//           sx={{
//             backgroundColor: '#1976d2',
//             color: '#ffffff',
//             display: 'flex',
//             justifyContent: 'space-between',
//             alignItems: 'center',
//           }}
//         >
//           <Typography variant="h6" component="div" color="#ffffff">
//             Customize Order
//           </Typography>
//           <IconButton onClick={handleClose} sx={{ color: '#ffffff' }}>
//             <Iconify icon="mingcute:xrp-fill" />
//           </IconButton>
//         </DialogTitle>
//         <DialogContent>
//           <CustomizeOrder
//             initialData={initialData}
//             refetch={refetchStores}
//             handleClose={handleClose}
//           />
//         </DialogContent>
//       </Dialog>
//     </DashboardContent>
//   );
// }

import React, { useEffect, useState } from 'react';
import { useGetOrdersItemsByUserQuery, useAssignOrderItemsMutation } from 'src/store/api/orderApi';
import { useGetUsersListQuery } from 'src/store/api/userManagement';
import { useGetStoresListQuery, type Store } from 'src/store/api/storesApi';
import {
  Box,
  Button,
  Checkbox,
  Grid,
  Paper,
  TextField,
  Typography,
  Chip,
  Divider,
  Pagination,
  CircularProgress,
  Alert,
  MenuItem,
  Fab,
  Popover,
} from '@mui/material';
import { Iconify } from 'src/components/iconify';
import { DashboardContent } from 'src/layouts/dashboard';
import { useAuth } from 'src/contexts/auth-context';
// Status color mapping
const statusColors = {
  Shipped: 'success',
  Pending: 'warning',
  Processing: 'info',
  Cancelled: 'error',
  Delivered: 'success',
  'In Transit': 'warning',
};

interface OrdersFormData {
  storeId: number;
  // appId: number;
  mainMenuDesc: string;
  startDate: string;
  status: string;
  endDate: string;
  createdOn: string;
  // createdBy: number;
  lastUpdatedOn: string;
  // lastUpdatedBy: number;
}

export function OrdersManagement() {
  const { user } = useAuth(); // Get user from auth context
  const [selectedOrders, setSelectedOrders] = useState<string[]>([]);
  const [searchQuery, setSearchQuery] = useState<string>('');
  const [page, setPage] = useState<number>(1);
  const [selectedUser, setSelectedUser] = useState<number | ''>('');
  const [pageSize, setPageSize] = useState<number>(10);
  const [userList, setUserList] = useState<any[]>([]);
  const [storesList, setStoresList] = useState<any[]>([]);
  const [anchorEl, setAnchorEl] = useState<HTMLElement | null>(null);

  const handleClick = (event: React.MouseEvent<HTMLElement>) => {
    setAnchorEl(event.currentTarget as HTMLElement);
  };

  const handleClose = () => {
    setAnchorEl(null);
  };

  const open = Boolean(anchorEl);
  const pId = open ? 'assign-orders-popover' : undefined;

  const [formData, setFormData] = useState<OrdersFormData>({
    storeId: 0,
    // appId: user?.appId || 0,
    mainMenuDesc: '',
    startDate: '',
    status: '',
    endDate: '',
    createdOn: new Date().toISOString(),
    // createdBy: user?.empId || 0,
    lastUpdatedOn: new Date().toISOString(),
    // lastUpdatedBy: user?.empId || 0,
  });
  // Fetch orders data using the API hook
  const {
    data,
    error: orderItemsError,
    isLoading,
  } = useGetOrdersItemsByUserQuery(
    {
      userId: user?.userId, // Replace with actual user ID or get from auth context
      storeId: formData.storeId, // Replace with actual store ID or get from context
      status: formData.status, // Default status filter
      startDate: formData.startDate, // Default start date filter
      endDate: formData.endDate, // Default end date filter
      recordCount: pageSize,
      pageNo: page,
    },
    {
      skip:
        !user?.userId ||
        !formData.storeId ||
        !formData.status ||
        !formData.startDate ||
        !formData.endDate,
    }
  );
  const {
    data: users,
    error: errorUsers,
    isLoading: isLoadingUsers,
    refetch: refetchUsers,
  } = useGetUsersListQuery();
  console.log('user', user);
  console.log('selectedOrders', selectedOrders);
  const [assignOrderItems, { isLoading: isAssigning }] = useAssignOrderItemsMutation();
  const { data: storesData, refetch: refetchStores } = useGetStoresListQuery();

  useEffect(() => {
    if (users?.result) {
      setUserList(
        users.result.map((row: any, index: number) => ({
          id: index,
          ...row,
        }))
      );
    }
  }, [users, refetchUsers]);

  useEffect(() => {
    if (storesData?.result) {
      setStoresList(
        storesData.result.map((row: any, index: number) => ({
          id: index,
          ...row,
        }))
      );
    }
  }, [storesData, refetchStores]);
  // Handle checkbox selection
  const handleSelectOrder = (orderId: string) => {
    if (selectedOrders.includes(orderId)) {
      setSelectedOrders(selectedOrders.filter((id) => id !== orderId));
    } else {
      setSelectedOrders([...selectedOrders, orderId]);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value: inputValue } = e.target; // Renamed 'value' to 'inputValue'
    setFormData((prev) => ({ ...prev, [name]: inputValue }));
  };
  // Handle page change
  const handlePageChange = (event: React.ChangeEvent<unknown>, value: number) => {
    setPage(value);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  if (isLoading) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', mt: 4 }}>
        <CircularProgress />
      </Box>
    );
  }

  if (orderItemsError) {
    return (
      <Alert severity="error" sx={{ mt: 2 }}>
        Error loading orders: {orderItemsError.toString()}
      </Alert>
    );
  }
  const handleAssignOrders = async () => {
    if (!selectedUser || selectedOrders.length === 0) return;

    const payload = {
      userId: selectedUser,
      orderItemStatus: 'assigned',
      orderItemIds: selectedOrders,
    };

    try {
      const response = await assignOrderItems(payload).unwrap();
      // toast.success('Orders successfully assigned!');
      setSelectedOrders([]); // Optionally clear selected orders
    } catch (error) {
      console.error('Assign orders failed:', error);
      // toast.error('Failed to assign orders.');
    }
  };
  return (
    <DashboardContent>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h4" component="h1" fontWeight="bold">
          Order Management
        </Typography>
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
          {/* <div> */}

          {/* </div> */}
          {/* <Button
            variant="contained"
            color="primary"
            disabled={selectedOrders.length === 0}
            sx={{ mr: 2 }}
            onClick={handleAssignOrders}
          >
            {isAssigning ? 'Assigning...' : 'Assign Orders'}
          </Button> */}
          <Button variant="contained" color="success" disabled={selectedOrders.length === 0}>
            Export Selected
          </Button>
          <Fab size="small" color="secondary" aria-label="add" onClick={handleClick}>
            {/* <AddIcon /> */}
            <Iconify icon="mingcute:add-line" />
          </Fab>

          <Popover
            id={pId}
            open={open}
            anchorEl={anchorEl}
            onClose={handleClose}
            anchorOrigin={{
              vertical: 'bottom',
              horizontal: 'left',
            }}
            transformOrigin={{
              vertical: 'top',
              horizontal: 'left',
            }}
          >
            <div style={{ padding: '16px', width: 300 }}>
              <TextField
                select
                label="User ID"
                variant="outlined"
                size="small"
                fullWidth
                value={selectedUser}
                onChange={(e) => setSelectedUser(Number(e.target.value))}
                sx={{ mb: 2 }}
              >
                {userList?.map((row) => (
                  <MenuItem key={row.userId} value={row.userId}>
                    {row.userName}
                  </MenuItem>
                ))}
              </TextField>

              <Button
                variant="contained"
                color="primary"
                disabled={selectedOrders.length === 0}
                onClick={() => {
                  handleAssignOrders();
                  handleClose(); // Optionally close popover after assigning
                }}
                fullWidth
              >
                {isAssigning ? 'Assigning...' : 'Assign Orders'}
              </Button>
            </div>
          </Popover>
        </Box>
      </Box>

      {/* Search and Filter Section */}
      {/* <Paper sx={{ p: 2, mb: 3, display: 'flex', gap: 2 }}>
       
        <TextField
          placeholder="Start Date"
          variant="outlined"
          size="small"
          // fullWidth
          value={searchQuery}
          // onChange={(e) => setSearchQuery(e.target.value)}
        />
        <TextField
          placeholder="End Date"
          variant="outlined"
          size="small"
          // fullWidth
          value={searchQuery}
          // onChange={(e) => setSearchQuery(e.target.value)}
        />
        <TextField
          select
          placeholder="Status"
          label="Status"
          variant="outlined"
          size="small"
          sx={{ width: '200px' }}
          value={searchQuery}
          // onChange={(e) => setSearchQuery(e.target.value)}
        >
          <option value="Shipped">Shipped</option>
          <option value="Pending">Pending</option>
          <option value="Processing">Processing</option>
          <option value="Delivered">Delivered</option>
        </TextField>
        <TextField
          select
          label="User ID"
          variant="outlined"
          size="small"
          sx={{ width: '200px' }}
          value={selectedUser} // You can make this stateful
          onChange={(e) => setSelectedUser(Number(e.target.value))} // Convert to number
        >
          {userList?.map((user) => (
            <MenuItem key={user.userId} value={user.userId}>
              {user.userName}
            </MenuItem>
          ))}
          
        </TextField>
      </Paper> */}
      <Paper sx={{ p: 2, mb: 3 }}>
        <Grid container spacing={2}>
          <Grid item xs={12} md={3}>
            <TextField
              label="Start Date"
              fullWidth
              size="small"
              type="date"
              InputLabelProps={{ shrink: true }}
              // InputProps={{ inputProps: { min: new Date().toISOString().split('T')[0] } }}
              name="startDate"
              onChange={handleChange}
              value={formData.startDate}
              required
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              label="End Date"
              fullWidth
              type="date"
              InputLabelProps={{ shrink: true }}
              size="small"
              name="endDate"
              onChange={handleChange}
              value={formData.endDate}
              required
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              select
              name="status"
              label="Status"
              variant="outlined"
              size="small"
              fullWidth
              value={formData.status}
              onChange={handleChange}

              // onChange={(e) => setSearchQuery(e.target.value)}
            >
              <MenuItem value="Shipped">Shipped</MenuItem>
              <MenuItem value="Unshipped">Unshipped</MenuItem>
              <MenuItem value="Cancelled">Cancelled</MenuItem>
              <MenuItem value="Pending">Pending</MenuItem>
            </TextField>
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              select
              label="Store"
              variant="outlined"
              size="small"
              fullWidth
              value={formData.storeId}
              name="storeId"
              // onChange={(e) => setSelectedUser(Number(e.target.value))}
              onChange={handleChange}
            >
              {storesList?.map((row) => (
                <MenuItem key={row.storeId} value={row.storeId}>
                  {row.storeName}
                </MenuItem>
              ))}
            </TextField>
          </Grid>
        </Grid>
      </Paper>

      {/* Order Cards */}
      {data?.result?.map((order, i) => (
        <Paper
          key={order.orderItemId}
          sx={{
            p: 2,
            // mb: 2,
            // borderRadius: 2,
            backgroundColor: i % 2 === 0 ? '#f0f8ff' : '#e6f7ff', // alternate colors
          }}
        >
          <Grid container alignItems="center" spacing={2}>
            <Grid item xs={0.5}>
              <Checkbox
                disabled={!!order.assignTo}
                checked={selectedOrders.includes(order.orderItemId)}
                onChange={() => handleSelectOrder(order.orderItemId)}
              />
            </Grid>
            <Grid item xs={1.5}>
              <img
                src={order.images}
                alt={order.title}
                style={{
                  width: 220,
                  height: 220,
                  objectFit: 'cover',
                  borderRadius: 4,
                }}
              />
            </Grid>
            <Grid item xs={10}>
              <Box sx={{ display: 'flex', justifyContent: 'space-between' }}>
                <Box>
                  <Typography variant="h6" fontWeight="bold">
                    #{order.amazonOrderId}
                  </Typography>
                  <Typography variant="body2">
                    Ordered: {new Date(order.purchaseDate).toLocaleDateString()}
                  </Typography>
                  <Typography fontWeight="bold" variant="body2">
                    {order.orderStatus}
                  </Typography>
                  {/* <Chip
                    label={order.orderStatus}
                    color={statusColors[order.orderStatus as keyof typeof statusColors] as any}
                    size="small"
                    sx={{ mb: 1 }}
                  /> */}
                  <Grid container spacing={1} sx={{ mt: 0 }}>
                    <Grid item xs={8}>
                      <Typography variant="body2">Title: {order.title}</Typography>
                      <Typography variant="body2">ASIN: {order.asin}</Typography>
                      <Typography variant="body2">Quantity: {order.quantityOrdered}</Typography>
                    </Grid>
                    <Grid item xs={2}>
                      <Typography variant="body2">Color: {order.color || 'N/A'}</Typography>
                      <Typography variant="body2">Size: {order.size || 'N/A'}</Typography>
                      <Typography variant="body2">Style: {order.style || 'N/A'}</Typography>
                    </Grid>
                    <Grid item xs={2}>
                      <Typography variant="body2">
                        Order Total: {order.orderTotalAmount} {order.orderCurrency}
                      </Typography>
                      <Typography variant="body2">Status: {order.orderItemStatus}</Typography>
                      <Typography
                        variant="body2"
                        sx={{
                          backgroundColor: '#cde6ed', // light gray background
                          p: 1, // padding
                          borderRadius: 1, // optional: rounded corners
                          display: 'inline-block', // prevents full width background
                        }}
                      >
                        Assigned To: {order.assignedToName}
                      </Typography>{' '}
                    </Grid>
                  </Grid>
                </Box>
                <Box sx={{ display: 'flex', flexDirection: 'column', alignItems: 'flex-end' }}>
                  <Chip
                    label={order.orderItemStatus}
                    color={statusColors[order.orderItemStatus as keyof typeof statusColors] as any}
                    size="small"
                    sx={{ mb: 1 }}
                  />
                </Box>
              </Box>

              <Box sx={{ mt: 2, display: 'flex', gap: 2 }}>
                <Typography variant="body2" fontWeight="bold">
                  Shipping to:
                </Typography>
                <Typography variant="body2">
                  {order.shippingCity}, {order.shippingState}, {order.shippingCountry}
                </Typography>
              </Box>

              <Box sx={{ mt: 2, display: 'flex', gap: 2 }}>
                <Button color="primary" size="small">
                  View Details
                </Button>
                <Button color="primary" size="small">
                  Print Invoice
                </Button>
                <Button color="primary" size="small">
                  Contact Customer
                </Button>
              </Box>
            </Grid>
          </Grid>
        </Paper>
      ))}

      {/* Pagination */}
      {data && data.totalRecords > pageSize && (
        <Box sx={{ display: 'flex', justifyContent: 'center', mt: 3 }}>
          <Pagination
            count={Math.ceil(data.totalRecords / pageSize)}
            page={page}
            onChange={handlePageChange}
            color="primary"
          />
        </Box>
      )}
    </DashboardContent>
  );
}
