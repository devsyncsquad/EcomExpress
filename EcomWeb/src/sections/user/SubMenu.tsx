import { useState, useEffect } from 'react';
import axios from 'axios';
import {
  Grid,
  TextField,
  Button,
  CircularProgress,
  MenuItem,
  Divider,
  Box,
  IconButton,
  Dialog,
  DialogContent,
  DialogTitle,
  Typography,
  Card,
  CardHeader,
  Chip,
} from '@mui/material';
import { useGetSubMenuListQuery } from 'src/store/api/userManagement';
import { Iconify } from 'src/components/iconify';
import ReuseableDataGrid from 'src/components/ReuseableDataGrid';
import { useAuth } from 'src/contexts/auth-context';
import { getApiBaseUrl } from 'src/utils/api-config';

const baseUrl = getApiBaseUrl();

interface SubMenuFormData {
  subMenuId: number;
  subMenuDesc: string;
  orderNo: number | undefined;
  enabled: string;
  link: string;
  icon: string;
  // mainMenuId: string;
  createdOn: string;
  createdBy: number;
  lastUpdatedOn: string;
  lastUpdatedBy: number;
}

interface SubMenuRowData {
  id: number;
  subMenuId: number;
  subMenuDesc: string;
  orderNo: number;
  enabled: string;
  link: string;
  icon: string;
  // mainMenuId: string;
  [key: string]: any;
}

interface Option {
  value: string;
  label: string;
}

export default function SubMenu() {
  const { user } = useAuth();
  const [initialData, setInitialData] = useState<SubMenuRowData | null>(null);
  const [isEdit, setIsEdit] = useState(false);
  const [formData, setFormData] = useState<SubMenuFormData>({
    subMenuId: 0,
    subMenuDesc: '',
    orderNo: 0,
    enabled: '',
    link: '',
    icon: '',
    // mainMenuId: '',
    createdOn: new Date().toISOString(),
    createdBy: user?.userId || 0,
    lastUpdatedBy: user?.userId || 0,
    lastUpdatedOn: new Date().toISOString(),
  });

  const options: Option[] = [
    { value: 'Y', label: 'Active' },
    { value: 'N', label: 'Inactive' },
  ];

  const [initialRows, setInitialRows] = useState<SubMenuRowData[]>([]);
  const [loading, setLoading] = useState(false);
  const [open, setOpen] = useState(false);
  const [selectedData, setSelectedData] = useState<SubMenuRowData | null>(null);

  const { data: subMenuList, refetch: refetchSubMenuList } = useGetSubMenuListQuery();
  useEffect(() => {
    if (subMenuList?.result) {
      setInitialRows(
        subMenuList.result.map((row: any, index: number) => ({
          id: index,
          ...row,
        }))
      );
    }
  }, [subMenuList]);

  console.log('subMenuList', subMenuList);
  console.log('formData', formData);

  useEffect(() => {
    if (initialData) {
      setFormData({
        subMenuId: initialData.subMenuId || 0,
        subMenuDesc: initialData.subMenuDesc || '',
        orderNo: initialData.orderNo || 0,
        enabled: initialData.enabled || '',
        link: initialData.link || '',
        icon: initialData.icon || '',
        // mainMenuId: initialData.mainMenuId || '',
        createdOn: initialData.createdOn || new Date().toISOString(),
        createdBy: initialData.createdBy || user?.userId || 0,
        lastUpdatedBy: user?.userId || 0,
        lastUpdatedOn: new Date().toISOString(),
      });
    }
  }, [initialData, user?.userId]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleSave = async () => {
    setLoading(true);
    try {
      // Add your save logic here
      const response = await axios.post(`${baseUrl}/UserManagement/SaveSubMenu`, formData); // Reset form after successful save
      setFormData({
        subMenuId: 0,
        subMenuDesc: '',
        orderNo: 0,
        enabled: '',
        link: '',
        icon: '',
        // mainMenuId: '',
        createdOn: new Date().toISOString(),
        createdBy: user?.userId || 0,
        lastUpdatedBy: user?.userId || 0,
        lastUpdatedOn: new Date().toISOString(),
      });
      refetchSubMenuList();
      setIsEdit(false);
    } catch (error) {
      console.error('Error saving data:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleClickOpen = (data: SubMenuRowData) => {
    setSelectedData(data);
    setOpen(true);
  };

  const handleClose = () => {
    setOpen(false);
  };

  const columns = [
    {
      field: 'subMenuDesc',
      headerName: 'Sub Menu Description',
      flex: 1,
    },
    {
      field: 'orderNo',
      headerName: 'Order No',
      flex: 1,
    },
    {
      field: 'link',
      headerName: 'Link',
      flex: 1,
    },
    {
      field: 'icon',
      headerName: 'Icon',
      flex: 1,
    },
    {
      field: 'enabled',
      headerName: 'Enabled',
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
    // {
    //   field: 'actions',
    //   headerName: 'Actions',
    //   renderCell: (params: { row: SubMenuRowData }) => (
    //     <div style={{ display: 'flex', justifyContent: 'space-around' }}>
    //       <IconButton color="primary" onClick={() => handleClickOpen(params.row)}>
    //         <Iconify icon="mingcute:user-add-2-line" />
    //       </IconButton>
    //     </div>
    //   ),
    // },
  ];

  return (
    <Box sx={{ width: '100%', typography: 'body1' }}>
      <Card variant="elevation">
        <CardHeader title="Add Menu" titleTypographyProps={{ style: { color: '#1976d2' } }} />
        <Grid container spacing={1} sx={{ paddingY: 2, paddingX: 2 }}>
          <Grid item xs={12} md={3}>
            <TextField
              label="Menu Description"
              fullWidth
              size="small"
              name="subMenuDesc"
              onChange={handleChange}
              value={formData.subMenuDesc}
              required
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              label="Order No"
              fullWidth
              size="small"
              name="orderNo"
              type="number"
              onChange={handleChange}
              value={formData.orderNo}
              required
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              label="Link"
              fullWidth
              size="small"
              name="link"
              onChange={handleChange}
              value={formData.link}
              required
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              label="Icon"
              fullWidth
              size="small"
              name="icon"
              onChange={handleChange}
              value={formData.icon}
              required
            />
          </Grid>

          <Grid item xs={12} md={3}>
            <TextField
              fullWidth
              select
              label="Enabled"
              name="enabled"
              value={formData.enabled}
              onChange={handleChange}
              size="small"
            >
              {options.map((option) => (
                <MenuItem key={option.value} value={option.value}>
                  {option.label}
                </MenuItem>
              ))}
            </TextField>
          </Grid>
          <Grid item xs={12} textAlign="right" sx={{ mt: 2 }}>
            <Button variant="contained" size="small" onClick={handleSave} disabled={loading}>
              {loading ? <CircularProgress sx={{ color: '#ffffff' }} size={24} /> : 'Save'}
            </Button>
          </Grid>

          <Divider color="#000000" sx={{ height: 1, width: '100%', my: 2 }} />

          <Grid item xs={12}>
            <ReuseableDataGrid
              initialRows={initialRows}
              iColumns={columns}
              disableDelete
              setInitialData={setInitialData}
              setIsEdit={setIsEdit}
            />
          </Grid>
        </Grid>
      </Card>
    </Box>
  );
}
