import { useState, useCallback, useEffect } from 'react';
import { GridColDef } from '@mui/x-data-grid';
import {
  Box,
  Dialog,
  Grid,
  DialogContent,
  DialogContentText,
  DialogTitle,
  Chip,
  IconButton,
  CardHeader,
  Card,
} from '@mui/material';
import Table from '@mui/material/Table';
import Button from '@mui/material/Button';
import TableBody from '@mui/material/TableBody';
import Typography from '@mui/material/Typography';
import TableContainer from '@mui/material/TableContainer';
import TablePagination from '@mui/material/TablePagination';

import { _users } from 'src/_mock';
import { DashboardContent } from 'src/layouts/dashboard';

import { Iconify } from 'src/components/iconify';
import { Scrollbar } from 'src/components/scrollbar';
import ReuseableDataGrid from 'src/components/ReuseableDataGrid';
import { useGetStoresListQuery, type Store } from 'src/store/api/storesApi';
import SaveStore from '../SaveStore';
import { getApiBaseUrl } from 'src/utils/api-config';

const baseUrl = getApiBaseUrl();
// ----------------------------------------------------------------------
interface StoreRow extends Store {
  id: number;
}

const defaultStore: StoreRow = {
  id: 0,
  storeId: 0,
  storeName: '',
  sellerId: '',
  marketplace: '',
  accessToken: '',
  refreshToken: '',
  clientId: '',
  clientSecret: '',
  awsAccessKey: '',
  awsSecretKey: '',
  awsRoleArn: '',
  awsRegion: '',
  storeStatus: 'N',
  syncStatus: '',
  lastSync: new Date().toISOString(),
  createdAt: new Date().toISOString(),
  updatedAt: new Date().toISOString(),
};

export function StoreView() {
  const [initialRows, setInitialRows] = useState<StoreRow[]>([]);
  // const [initialData, setInitialData] = useState<StoreRow>(defaultStore);
  const [initialData, setInitialData] = useState<StoreRow | null>(null);

  const { data: storesData, error, isLoading, refetch: refetchStores } = useGetStoresListQuery();
  console.log('initialData', initialData);
  useEffect(() => {
    if (storesData?.result) {
      setInitialRows(
        storesData.result.map((row: any, index: number) => ({
          id: index,
          ...row,
        }))
      );
    }
  }, [storesData, refetchStores]);
  const [open, setOpen] = useState(false);
  // const handleClickOpen = () => {
  //   setOpen(true);
  // };
  const handleClickOpen = (data: StoreRow) => {
    // setInitialData(data);
    setOpen(true);
    setInitialData(null);
  };
  const handleClose = () => {
    setOpen(false);
  };
  // const notFound = !dataFiltered.length && !!filterName;
  const columns = [
    {
      field: 'storeId',
      headerName: 'Store ID',
      // width: 5,
      flex: 0.5,
    },
    {
      field: 'storeName',
      headerName: 'Store Name',
      // width: 100,
      flex: 1,
    },
    {
      field: 'sellerId',
      headerName: 'Seller ID',
      // width: 50,
      flex: 0.5,
    },
    {
      field: 'marketplace',
      headerName: 'Marketplace',
      // width: 50,
      flex: 1,
    },
    // {
    //   field: 'storeStatus',
    //   headerName: 'Store Status',
    //   // width: 50,
    //   flex: 1,
    //   renderCell: (params: any) => (params.value === 'Y' ? 'Active' : 'Inactive'), // Converts 'Y' to 'Active' and 'N' to 'Inactive'
    // },
    {
      field: 'storeStatus',
      headerName: 'Store Status',
      flex: 1,
      renderCell: (params: any) => {
        const isActive = params.value === 'Y';
        return (
          <Chip
            label={isActive ? 'Active' : 'Inactive'}
            sx={{
              backgroundColor: isActive ? 'rgba(34,197,94,0.1)' : 'rgba(239,68,68,0.1)', // light green / red bg
              color: isActive ? '#059669' : '#dc2626', // green / red text
              fontWeight: 'bold',
              borderRadius: '8px',
              height: '24px',
              fontSize: '0.75rem',
            }}
            size="small"
          />
        );
      },
    },
    {
      field: 'createdAt',
      headerName: 'Created on',
      flex: 1,
      renderCell: (params: any) => {
        const date = new Date(params.value);
        return date.toLocaleString(); // Formats the date into a readable format
      },
    },
  ];

  return (
    <DashboardContent>
      <Box display="flex" alignItems="center" mb={5}>
        <Typography variant="h4" flexGrow={1}>
          Stores Management
        </Typography>
        <Button
          variant="contained"
          color="inherit"
          startIcon={<Iconify icon="mingcute:add-line" />}
          onClick={() => handleClickOpen(defaultStore)}
        >
          Add New Store
        </Button>
      </Box>
      <Card variant="elevation">
        <CardHeader title="Store Details" titleTypographyProps={{ style: { color: '#1976d2' } }} />
        <Grid container spacing={1} sx={{ padding: 5 }}>
          {' '}
          <ReuseableDataGrid
            initialRows={initialRows}
            iColumns={columns}
            deleteBy="storeId"
            deleteApi={`${baseUrl}/Stores/DeleteStore?storeId=`}
            refetch={refetchStores}
            setInitialData={setInitialData}
            setOpenI={setOpen}
          />{' '}
        </Grid>
      </Card>

      <Dialog open={open} onClose={handleClose} fullWidth maxWidth="lg">
        <DialogTitle
          sx={{
            backgroundColor: '#1976d2',
            color: '#ffffff',
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
          }}
        >
          <Typography variant="h6" component="div" color="#ffffff">
            Add New Store
          </Typography>
          <IconButton onClick={handleClose} sx={{ color: '#ffffff' }}>
            {/* <CloseIcon /> */}
            <Iconify icon="mingcute:xrp-fill" />
          </IconButton>
        </DialogTitle>
        <DialogContent>
          <SaveStore initialData={initialData} refetch={refetchStores} handleClose={handleClose} />
        </DialogContent>
      </Dialog>
    </DashboardContent>
  );
}
