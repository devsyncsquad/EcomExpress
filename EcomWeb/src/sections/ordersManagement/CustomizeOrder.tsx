import { useState, useRef, useEffect } from 'react';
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
  Typography,
  InputLabel,
  FormControl,
  Tab,
  Select,
  SelectChangeEvent,
  Dialog,
  DialogContent,
  IconButton,
  ImageList,
  ImageListItem,
} from '@mui/material';
import { TabContext, TabList, TabPanel } from '@mui/lab';

import { Iconify } from 'src/components/iconify';
import { useGetOrderItemsQuery, type OrderItem } from 'src/store/api/orderApi';

import ReuseableDataGrid from 'src/components/ReuseableDataGrid';
import { getApiBaseUrl } from 'src/utils/api-config';

const baseUrl = getApiBaseUrl();
// StoreRow interface to match what you're passing in

interface orderItemRow extends OrderItem {
  id: number;
}

interface StoreRow {
  orderId: number;
  amazonOrderId: string;
  purchaseDate: string;
  orderStatus: string;
  salesChannel: string;
  fulfillmentChannel: string;
  orderType: string;
  paymentMethod: string;
  shippingState: string;
  isCustomize: string;
  // Add other properties as needed
}

// Define the props interface
interface CustomizeOrderProps {
  initialData: StoreRow | null;
  refetch?: () => void;
  handleClose: () => void;
}

interface OrderFormData {
  orderId: number;
  amazonOrderId: string;
  purchaseDate: string;
  imageFile: File | null;
  shipmentStatus: string;
  electronicInvoiceStatus: string;
  customerType: string;
  salesChannel: string;
  currency: string;
  paymentMethod: string;
  fulfillmentChannel: string;
  state: string;
  existingImagePath: string | null;
}

const CustomizeOrder = ({ initialData, refetch, handleClose }: CustomizeOrderProps) => {
  const [formData, setFormData] = useState<OrderFormData>({
    orderId: initialData?.orderId || 0,
    amazonOrderId: initialData?.amazonOrderId || '',
    purchaseDate: initialData?.purchaseDate ? initialData.purchaseDate.split('T')[0] : '',
    imageFile: null,
    shipmentStatus: initialData?.orderStatus || 'Pending PickUp',
    electronicInvoiceStatus: 'Not Required',
    customerType: initialData?.orderType || 'StandardOrder',
    salesChannel: initialData?.salesChannel || 'Amazon.com',
    currency: 'USD',
    paymentMethod: initialData?.paymentMethod || '',
    fulfillmentChannel: initialData?.fulfillmentChannel || 'MFN',
    state: initialData?.shippingState || '',
    existingImagePath: initialData?.isCustomize || null,
  });

  const fileInputRef = useRef<HTMLInputElement>(null);
  const [loading, setLoading] = useState(false);
  const [previewImage, setPreviewImage] = useState<string | null>(null);
  const { data: orderItemsData, refetch: refetchOrderItemsData } = useGetOrderItemsQuery({
    amazonOrderId: formData?.amazonOrderId,
  });
  console.log('GetOrderItemsQuery data:', orderItemsData);

  const [initialRows, setInitialRows] = useState<orderItemRow[]>([]);

  useEffect(() => {
    if (orderItemsData?.result) {
      setInitialRows(
        orderItemsData.result.map((row: any, index: number) => ({
          id: index,
          ...row,
        }))
      );
    }
  }, [orderItemsData, refetchOrderItemsData]);

  useEffect(() => {
    // Set the preview image if there's an existing image path
    if (formData.existingImagePath) {
      setPreviewImage(formData.existingImagePath);
    }
  }, [formData.existingImagePath]);

  const paymentMethods = ['Credit Card', 'PayPal', 'Bank Transfer', 'Cash on Delivery', 'Other'];

  const fulfillmentChannels = ['Amazon FBA', 'MFN', 'Merchant Fulfilled', 'Seller Fulfilled Prime'];

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleSelectChange = (e: SelectChangeEvent<string>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (e.target.files && e.target.files[0]) {
      const file = e.target.files[0];
      setFormData((prev) => ({ ...prev, imageFile: file }));

      // Create a preview URL for the selected image
      const reader = new FileReader();
      reader.onload = () => {
        setPreviewImage(reader.result as string);
      };
      reader.readAsDataURL(file);
    }
  };

  const handleSave = async () => {
    setLoading(true);
    try {
      const formDataToSend = new FormData();
      // Send OrderId as an integer
      formDataToSend.append('OrderId', formData.orderId.toString());

      // Only append the image file if a new one is selected
      if (formData.imageFile) {
        formDataToSend.append('IsCustomize', formData.imageFile);
      }

      const response = await axios.put(`${baseUrl}/orders/CustomizeOrder`, formDataToSend, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      });

      if (refetch) refetch();
      handleClose();
    } catch (error) {
      console.error('Error updating order:', error);
    } finally {
      setLoading(false);
    }
  };
  const [value, setValue] = useState('1');
  const handleChangeTabs = (event: React.SyntheticEvent, newValue: string) => {
    setValue(newValue);
  };
  const [open, setOpen] = useState(false);

  const columns = [
    {
      field: 'amazonOrderId',
      headerName: 'Oder ID',
      width: 180,
      // flex: 0.5,
    },
    // {
    //   field: 'title',
    //   headerName: 'Title',
    //   width: 280,
    //   // flex: 0.5,
    // },
    {
      field: 'itemName',
      headerName: 'Item Name',
      width: 280,
      // flex: 0.5,
    },
    {
      field: 'quantityOrdered',
      headerName: 'Quantity ',
      width: 50,
      // flex: 0.5,
    },
    {
      field: 'images',
      headerName: 'Image',
      width: 120,
      renderCell: (params: any) => {
        const mainImage =
          params.value.find((img: any) => img.variant === 'MAIN') || params.value[0];

        return (
          <>
            <Box
              sx={{
                width: 80,
                height: 80,
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                cursor: 'pointer',
              }}
              onClick={() => setOpen(true)}
            >
              {mainImage && (
                <img
                  src={mainImage.link}
                  alt="Product"
                  style={{
                    maxWidth: '100%',
                    maxHeight: '100%',
                    objectFit: 'contain',
                  }}
                />
              )}
            </Box>

            <Dialog open={open} onClose={() => setOpen(false)} maxWidth="md">
              <DialogContent>
                <ImageList cols={3} gap={8}>
                  {params.value.map((img: any, index: number) => (
                    <ImageListItem key={index}>
                      <img src={img.link} alt={`Product view ${index + 1}`} loading="lazy" />
                    </ImageListItem>
                  ))}
                </ImageList>
              </DialogContent>
            </Dialog>
          </>
        );
      },
    },
  ];
  return (
    <Box sx={{ width: '100%', typography: 'body1' }}>
      <TabContext value={value}>
        <Box sx={{ borderBottom: 1, borderColor: 'divider' }}>
          <TabList
            onChange={handleChangeTabs}
            sx={{
              '& .MuiTab-root': {
                minHeight: '25px', // Reduce tab height
                fontSize: '13px', // Reduce font size
                padding: '10px 22px', // Reduce padding
              },
            }}
          >
            <Tab
              icon={<Iconify icon="mingcute:menu-line" />}
              label="Order Header"
              value="1"
              iconPosition="start"
              sx={(theme) => ({
                '& .MuiTouchRipple-child': {
                  backgroundColor: `${theme.palette.primary.main} !important`,
                },
              })}
            />
            <Tab
              icon={<Iconify icon="mingcute:list-expansion-line" />}
              label="Order Details"
              value="2"
              iconPosition="start"
              sx={(theme) => ({
                '& .MuiTouchRipple-child': {
                  backgroundColor: `${theme.palette.primary.main} !important`,
                },
              })}
            />
          </TabList>
        </Box>

        <TabPanel value="1">
          <Card variant="elevation">
            <CardHeader title="Customize/Edit Order Details" />

            {/* Section 01: Order Information */}
            <Box sx={{ p: 3, borderBottom: '1px solid #eee' }}>
              <Typography variant="h6" sx={{ mb: 2 }}>
                01. Order Information
              </Typography>

              <Grid container spacing={2}>
                <Grid item xs={12}>
                  <Typography variant="subtitle2">Order ID*</Typography>
                  <TextField
                    fullWidth
                    size="small"
                    name="orderId"
                    value={formData.orderId}
                    onChange={handleChange}
                    disabled={!!initialData?.orderId}
                    placeholder="Order ID"
                  />
                </Grid>

                <Grid item xs={12}>
                  <Typography variant="subtitle2">Purchase Date</Typography>
                  <TextField
                    fullWidth
                    size="small"
                    type="date"
                    name="purchaseDate"
                    value={formData.purchaseDate}
                    onChange={handleChange}
                    InputLabelProps={{ shrink: true }}
                  />
                </Grid>

                <Grid item xs={12}>
                  <Typography variant="subtitle2">Upload Image</Typography>
                  <input
                    type="file"
                    ref={fileInputRef}
                    onChange={handleFileChange}
                    accept="image/*"
                    style={{ display: 'none' }}
                  />
                  <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                    <Button variant="outlined" onClick={() => fileInputRef.current?.click()}>
                      {formData.imageFile ? formData.imageFile.name : 'Choose File'}
                    </Button>
                    {previewImage && (
                      <Box sx={{ mt: 1, mb: 1 }}>
                        <img
                          src={previewImage}
                          alt="Order preview"
                          style={{ maxHeight: '80px', maxWidth: '100%', objectFit: 'contain' }}
                        />
                      </Box>
                    )}
                  </Box>
                </Grid>

                <Grid item xs={12}>
                  <Typography variant="subtitle2">Default Shipment Address</Typography>
                  <Typography>2221 Westlake Ave</Typography>
                </Grid>
              </Grid>
            </Box>

            {/* Section 02: Status Information */}
            <Box sx={{ p: 3, borderBottom: '1px solid #eee' }}>
              <Typography variant="h6" sx={{ mb: 2 }}>
                02. Status Information
              </Typography>

              <Grid container spacing={2}>
                <Grid item xs={12} md={6}>
                  <FormControl fullWidth size="small">
                    <InputLabel>Shipment Status</InputLabel>
                    <Select
                      name="shipmentStatus"
                      value={formData.shipmentStatus}
                      onChange={handleSelectChange}
                      label="Shipment Status"
                    >
                      <MenuItem value="Pending PickUp">Pending PickUp</MenuItem>
                      <MenuItem value="Shipped">Shipped</MenuItem>
                      <MenuItem value="Delivered">Delivered</MenuItem>
                    </Select>
                  </FormControl>
                </Grid>

                <Grid item xs={12} md={6}>
                  <FormControl fullWidth size="small">
                    <InputLabel>Electronic Invoice Status</InputLabel>
                    <Select
                      name="electronicInvoiceStatus"
                      value={formData.electronicInvoiceStatus}
                      onChange={handleSelectChange}
                      label="Electronic Invoice Status"
                    >
                      <MenuItem value="Not Required">Not Required</MenuItem>
                      <MenuItem value="Required">Required</MenuItem>
                      <MenuItem value="Sent">Sent</MenuItem>
                    </Select>
                  </FormControl>
                </Grid>

                <Grid item xs={12} md={6}>
                  <FormControl fullWidth size="small">
                    <InputLabel>Customer</InputLabel>
                    <Select
                      name="customerType"
                      value={formData.customerType}
                      onChange={handleSelectChange}
                      label="Customer"
                    >
                      <MenuItem value="StandardOrder">Standard Order</MenuItem>
                      <MenuItem value="PremiumOrder">Premium Order</MenuItem>
                      <MenuItem value="BusinessOrder">Business Order</MenuItem>
                    </Select>
                  </FormControl>
                </Grid>

                <Grid item xs={12} md={6}>
                  <FormControl fullWidth size="small">
                    <InputLabel>Sales Channel</InputLabel>
                    <Select
                      name="salesChannel"
                      value={formData.salesChannel}
                      onChange={handleSelectChange}
                      label="Sales Channel"
                    >
                      <MenuItem value="Amazon.com">Amazon</MenuItem>
                      <MenuItem value="eBay">eBay</MenuItem>
                      <MenuItem value="Walmart">Walmart</MenuItem>
                    </Select>
                  </FormControl>
                </Grid>

                <Grid item xs={12} md={6}>
                  <FormControl fullWidth size="small">
                    <InputLabel>Currency</InputLabel>
                    <Select
                      name="currency"
                      value={formData.currency}
                      onChange={handleSelectChange}
                      label="Currency"
                    >
                      <MenuItem value="USD">USD</MenuItem>
                      <MenuItem value="EUR">EUR</MenuItem>
                      <MenuItem value="GBP">GBP</MenuItem>
                    </Select>
                  </FormControl>
                </Grid>

                <Grid item xs={12} md={6}>
                  <FormControl fullWidth size="small">
                    <InputLabel>Payment Method</InputLabel>
                    <Select
                      name="paymentMethod"
                      value={formData.paymentMethod}
                      onChange={handleSelectChange}
                      label="Payment Method"
                    >
                      {paymentMethods.map((method) => (
                        <MenuItem key={method} value={method}>
                          {method}
                        </MenuItem>
                      ))}
                    </Select>
                  </FormControl>
                </Grid>

                <Grid item xs={12}>
                  <FormControl fullWidth size="small">
                    <InputLabel>Fulfillment Channel</InputLabel>
                    <Select
                      name="fulfillmentChannel"
                      value={formData.fulfillmentChannel}
                      onChange={handleSelectChange}
                      label="Fulfillment Channel"
                    >
                      {fulfillmentChannels.map((channel) => (
                        <MenuItem key={channel} value={channel}>
                          {channel}
                        </MenuItem>
                      ))}
                    </Select>
                  </FormControl>
                </Grid>
              </Grid>
            </Box>

            {/* Customize Order Section */}
            <Box sx={{ p: 3 }}>
              <Typography variant="h6" sx={{ mb: 2 }}>
                Customize Order
              </Typography>
              <FormControl fullWidth size="small">
                <InputLabel>State</InputLabel>
                <Select
                  name="state"
                  value={formData.state}
                  onChange={handleSelectChange}
                  label="State"
                >
                  <MenuItem value="CA">California</MenuItem>
                  <MenuItem value="NY">New York</MenuItem>
                  <MenuItem value="TX">Texas</MenuItem>
                </Select>
              </FormControl>
            </Box>

            <Box sx={{ p: 3, textAlign: 'right' }}>
              <Button
                variant="contained"
                onClick={handleSave}
                disabled={loading}
                sx={{ minWidth: 120 }}
              >
                {loading ? <CircularProgress size={24} /> : 'Save Changes'}
              </Button>
            </Box>
          </Card>
        </TabPanel>
        <TabPanel value="2">
          <Card variant="elevation">
            <CardHeader title="Order Details" />

            {/* Section 01: Order Information */}
            <Box sx={{ p: 3, borderBottom: '1px solid #eee' }}>
              <ReuseableDataGrid initialRows={initialRows} iColumns={columns} hideAction />
            </Box>
          </Card>
        </TabPanel>
      </TabContext>
    </Box>
  );
};

export default CustomizeOrder;
