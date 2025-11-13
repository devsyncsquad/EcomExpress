import { useState, useEffect } from 'react';
import axios from 'axios';
import {
  Grid,
  TextField,
  Button,
  CircularProgress,
  MenuItem,
  Box,
  Card,
  CardHeader,
} from '@mui/material';
import { getApiBaseUrl } from 'src/utils/api-config';

const baseUrl = getApiBaseUrl();

// Type definitions based on the provided data
interface StoreFormData {
  id?: number;
  storeId: number;
  storeName: string;
  sellerId: string;
  marketplace: string;
  refreshToken: string;
  clientId: string;
  clientSecret: string;
  awsAccessKey: string;
  awsSecretKey: string;
  awsRoleArn: string;
  storeStatus: string;
  syncStatus: string;
  lastSync: string;
  createdAt: string;
  updatedAt: string;
}

interface StoreStatusOption {
  value: string;
  label: string;
}

interface SaveStoreProps {
  initialData?: StoreFormData | null;
  refetch?: () => void;
  handleClose: () => void;
}

const SaveStore = ({ initialData, refetch, handleClose }: SaveStoreProps) => {
  const [formData, setFormData] = useState<StoreFormData>({
    storeId: 0,
    storeName: '',
    sellerId: '',
    marketplace: '',
    refreshToken: '',
    clientId: '',
    clientSecret: '',
    awsAccessKey: '',
    awsSecretKey: '',
    awsRoleArn: '',
    storeStatus: '',
    syncStatus: '',
    lastSync: new Date().toISOString(),
    createdAt: new Date().toISOString(),
    updatedAt: new Date().toISOString(),
  });

  const [loading, setLoading] = useState(false);

  const storeStatusOptions: StoreStatusOption[] = [
    { value: 'Y', label: 'Active' },
    { value: 'N', label: 'Inactive' },
  ];

  useEffect(() => {
    if (initialData) {
      setFormData({
        id: initialData.id,
        storeId: initialData.storeId || 0,
        storeName: initialData.storeName || '',
        sellerId: initialData.sellerId || '',
        marketplace: initialData.marketplace || '',
        refreshToken: initialData.refreshToken || '',
        clientId: initialData.clientId || '',
        clientSecret: initialData.clientSecret || '',
        awsAccessKey: initialData.awsAccessKey || '',
        awsSecretKey: initialData.awsSecretKey || '',
        awsRoleArn: initialData.awsRoleArn || '',
        storeStatus: initialData.storeStatus || 'N',
        syncStatus: initialData.syncStatus || '',
        lastSync: initialData.lastSync || new Date().toISOString(),
        createdAt: initialData.createdAt || new Date().toISOString(),
        updatedAt: initialData.updatedAt || new Date().toISOString(),
      });
    }
  }, [initialData]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleSave = async () => {
    setLoading(true);
    try {
      const response = await axios.post(`${baseUrl}/Stores/SaveStore`, formData);
      // Reset form after successful save if needed
      // if (!initialData) {
      setFormData({
        storeId: 0,
        storeName: '',
        sellerId: '',
        marketplace: '',
        refreshToken: '',
        clientId: '',
        clientSecret: '',
        awsAccessKey: '',
        awsSecretKey: '',
        awsRoleArn: '',
        storeStatus: 'N',
        syncStatus: '',
        lastSync: new Date().toISOString(),
        createdAt: new Date().toISOString(),
        updatedAt: new Date().toISOString(),
      });
      if (refetch) {
        refetch();
        handleClose();
      } // Call refetch to refresh the store list after saving
      // }
    } catch (error) {
      console.error('Error saving store data:', error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <Box sx={{ width: '100%', typography: 'body1' }}>
      <Card variant="elevation">
        <CardHeader title="Store Details" titleTypographyProps={{ style: { color: '#1976d2' } }} />
        <Grid container spacing={2} sx={{ padding: 3 }}>
          <Grid item xs={12} md={4}>
            <TextField
              label="Store ID"
              fullWidth
              size="small"
              type="number"
              name="storeId"
              onChange={handleChange}
              value={formData.storeId}
              required
            />
          </Grid>
          <Grid item xs={12} md={4}>
            <TextField
              label="Store Name"
              fullWidth
              size="small"
              name="storeName"
              onChange={handleChange}
              value={formData.storeName}
              required
            />
          </Grid>
          <Grid item xs={12} md={4}>
            <TextField
              label="Seller ID"
              fullWidth
              size="small"
              name="sellerId"
              onChange={handleChange}
              value={formData.sellerId}
              required
            />
          </Grid>
          <Grid item xs={12} md={4}>
            <TextField
              label="Marketplace"
              fullWidth
              size="small"
              name="marketplace"
              onChange={handleChange}
              value={formData.marketplace}
              required
            />
          </Grid>
          <Grid item xs={12} md={4}>
            <TextField
              label="Refresh Token"
              fullWidth
              size="small"
              name="refreshToken"
              onChange={handleChange}
              value={formData.refreshToken}
              required
            />
          </Grid>
          <Grid item xs={12} md={4}>
            <TextField
              label="Client ID"
              fullWidth
              size="small"
              name="clientId"
              onChange={handleChange}
              value={formData.clientId}
              required
            />
          </Grid>
          <Grid item xs={12} md={4}>
            <TextField
              label="Client Secret"
              fullWidth
              size="small"
              name="clientSecret"
              onChange={handleChange}
              value={formData.clientSecret}
              required
            />
          </Grid>
          <Grid item xs={12} md={4}>
            <TextField
              label="AWS Access Key"
              fullWidth
              size="small"
              name="awsAccessKey"
              onChange={handleChange}
              value={formData.awsAccessKey}
              required
            />
          </Grid>
          <Grid item xs={12} md={4}>
            <TextField
              label="AWS Secret Key"
              fullWidth
              size="small"
              name="awsSecretKey"
              onChange={handleChange}
              value={formData.awsSecretKey}
              required
            />
          </Grid>
          <Grid item xs={12} md={4}>
            <TextField
              label="AWS Role ARN"
              fullWidth
              size="small"
              name="awsRoleArn"
              onChange={handleChange}
              value={formData.awsRoleArn}
              required
            />
          </Grid>
          <Grid item xs={12} md={4}>
            <TextField
              fullWidth
              select
              label="Store Status"
              name="storeStatus"
              value={formData.storeStatus}
              onChange={handleChange}
              size="small"
            >
              {storeStatusOptions.map((option) => (
                <MenuItem key={option.value} value={option.value}>
                  {option.label}
                </MenuItem>
              ))}
            </TextField>
          </Grid>
          <Grid item xs={12} textAlign="right" sx={{ mt: 2 }}>
            <Button variant="contained" size="medium" onClick={handleSave} disabled={loading}>
              {loading ? <CircularProgress sx={{ color: '#ffffff' }} size={24} /> : 'Save Store'}
            </Button>
          </Grid>
        </Grid>
      </Card>
    </Box>
  );
};

export default SaveStore;
