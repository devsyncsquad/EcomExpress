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
  Card,
  CardHeader,
  Chip,
} from '@mui/material';
import ReuseableDataGrid from 'src/components/ReuseableDataGrid';
import { useGetRoleListQuery } from 'src/store/api/userManagement';
import { useAuth } from 'src/contexts/auth-context';
import { getApiBaseUrl } from 'src/utils/api-config';

const baseUrl = getApiBaseUrl();

interface Option {
  value: string;
  label: string;
}

export default function Roles() {
  // const user = { empId: '12345' }; // Example user object
  const { user } = useAuth(); // Get the user from the auth context
  const [formData, setFormData] = useState({
    roleId: 0,
    roleName: '',
    description: '',
    defaultUrl: '',
    enabled: '',
    createdOn: new Date().toISOString(),
    createdBy: user?.userId,
    lastUpdatedOn: new Date().toISOString(),
    lastUpdatedBy: user?.userId,
  });

  const options: Option[] = [
    { value: 'Y', label: 'Yes' },
    { value: 'N', label: 'No' },
  ];

  const [initialRows, setInitialRows] = useState<any[]>([]);
  const [initialData, setInitialData] = useState<any>({});

  const [loading, setLoading] = useState(false);

  const { data: roleListData, refetch: refetchRoles } = useGetRoleListQuery();
  useEffect(() => {
    if (initialData) {
      setFormData({
        roleId: initialData?.roleId || 0,
        roleName: initialData?.roleName || '',
        description: initialData.description || '',
        defaultUrl: initialData.defaultUrl || '',
        enabled: initialData.enabled || '',

        createdOn: initialData.createdOn || new Date().toISOString(),
        createdBy: initialData.createdBy || user?.userId || 0,
        lastUpdatedOn: new Date().toISOString(),
        lastUpdatedBy: user?.userId || 0,
      });
    }
  }, [initialData, user?.userId]);
  useEffect(() => {
    if (roleListData?.result) {
      setInitialRows(
        roleListData.result.map((row: any, index: number) => ({
          id: index,
          ...row,
        }))
      );
    }
  }, [roleListData, refetchRoles]);

  console.log('Role List Data:', roleListData);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleSave = async () => {
    setLoading(true);
    try {
      const response = await axios.post(`${baseUrl}/UserManagement/SaveRole`, formData);
      console.log('Saving data:', formData);
      // Reset form after successful save
      setFormData({
        roleId: 0,
        roleName: '',
        description: '',
        defaultUrl: '',
        enabled: '',
        createdOn: new Date().toISOString(),
        createdBy: user?.userId,
        lastUpdatedOn: new Date().toISOString(),
        lastUpdatedBy: user?.userId,
      });
      refetchRoles(); // Refetch the role list after saving
    } catch (error) {
      console.error('Error saving data:', error);
    } finally {
      setLoading(false);
    }
  };

  const columns = [
    {
      field: 'roleName',
      headerName: 'Role Name',
      flex: 1,
    },
    {
      field: 'description',
      headerName: 'Description',
      flex: 1,
    },
    {
      field: 'defaultUrl',
      headerName: 'Default URL',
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
  ];

  return (
    <Box sx={{ width: '100%', typography: 'body1' }}>
      <Card variant="elevation">
        <CardHeader title="Add Roles" titleTypographyProps={{ style: { color: '#1976d2' } }} />
        <Grid container spacing={1} sx={{ paddingY: 2, paddingX: 2 }}>
          <Grid item xs={12} md={3}>
            <TextField
              label="Role Name"
              fullWidth
              size="small"
              name="roleName"
              onChange={handleChange}
              value={formData.roleName}
              required
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              label="Description"
              fullWidth
              size="small"
              name="description"
              onChange={handleChange}
              value={formData.description}
              required
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              label="Default URL"
              fullWidth
              size="small"
              name="defaultUrl"
              onChange={handleChange}
              value={formData.defaultUrl}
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
              setInitialData={setInitialData}
              hideDelete
            />
          </Grid>
        </Grid>
      </Card>
    </Box>
  );
}
