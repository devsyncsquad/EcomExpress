import React, { useState, useEffect } from 'react';
import {
  Grid,
  TextField,
  Button,
  CircularProgress,
  Box,
  Divider,
  MenuItem,
  Card,
  CardHeader,
} from '@mui/material';
import { useGetRoleListQuery } from 'src/store/api/userManagement';

// import VisibilityOutlinedIcon from '@mui/icons-material/VisibilityOutlined';
// import ReuseableDataGrid from '../ReuseableDataGrid';
import ReuseableDataGrid from 'src/components/ReuseableDataGrid';
// import { useUser } from 'context/User';
import { useAuth } from 'src/contexts/auth-context';
import axios from 'axios';

// Define TypeScript interfaces
interface UserData {
  userName: string;
  userId: number;
}

interface RoleData {
  roleId: number;
  roleName: string;
}

interface AssignedRoleData {
  id: number;
  userRoleId: number;
  userName: string;
  roleId: number;
  roleName: string;
  // startDate: string;
  // endDate: string;
  isMainRole: string;
  enabled: string;
  createdOn: string;
  createdBy: number;
}

interface FormDataType {
  userRoleId: number;
  userId: number | undefined;
  roleId: number | string;
  // startDate: string;
  // endDate: string;
  isMainRole: string;
  enabled: string;
  showAllOrders: string;
  createdOn: string;
  createdBy: number | undefined;
  updatedOn: string;
  updatedBy: number | undefined;
}

interface AssignUserRolesProps {
  userData: UserData | null;
  setAdditionalProcessData?: (data: any) => void;
  refetchUsers?: () => void;
  handleClickOpen?: (data: any) => void;
}

const AssignUserRoles: React.FC<AssignUserRolesProps> = ({
  userData,
  setAdditionalProcessData,
  refetchUsers,
  handleClickOpen,
}) => {
  const baseUrl = import.meta.env.VITE_APP_API_BASE_URL as string;
  const { user } = useAuth();
  const [initialData, setInitialData] = useState<AssignedRoleData | null>(null);
  const [isEdit, setIsEdit] = useState<boolean>(false);
  const [loading, setLoading] = useState<boolean>(false);
  const [initialRows, setInitialRows] = useState<AssignedRoleData[]>([]);
  const [roles, setRoles] = useState<RoleData[]>([]);

  // Form data state
  const [formData, setFormData] = useState<FormDataType>({
    userRoleId: 0,
    userId: userData?.userId,
    roleId: '',
    // startDate: '',
    // endDate: '',
    isMainRole: '',
    enabled: '',
    showAllOrders: '',
    createdOn: new Date().toISOString(),
    createdBy: user?.userId,
    updatedOn: new Date().toISOString(),
    updatedBy: user?.userId,
  });

  // Options for dropdown selects
  const options = [
    { value: 'Y', label: 'Yes' },
    { value: 'N', label: 'No' },
  ];

  // Update form data when initialData changes
  useEffect(() => {
    if (initialData) {
      setFormData({
        userRoleId: initialData.userRoleId || 0,
        userId: userData?.userId,
        roleId: initialData.roleId || '',
        // startDate: initialData.startDate || '',
        // endDate: initialData.endDate || '',
        isMainRole: initialData.isMainRole || '',
        enabled: initialData.enabled || '',
        showAllOrders: '',
        createdOn: initialData.createdOn || new Date().toISOString(),
        createdBy: initialData.createdBy || user?.userId,
        updatedOn: new Date().toISOString(),
        updatedBy: user?.userId,
      });
    }
  }, [initialData, userData?.userId, user?.userId]);

  const { data: roleListData, refetch: refetchRoles } = useGetRoleListQuery();
  useEffect(() => {
    if (roleListData?.result) {
      setRoles(
        roleListData.result.map((row: any, index: number) => ({
          id: index,
          ...row,
        }))
      );
    }
  }, [roleListData, refetchRoles]);
  // Fetch roles data
  // const fetchRoles = async () => {
  //   try {
  //     const response = await axios.get(`${baseUrl}Users/GetRoleList`);
  //     if (response.data && response.data.result) {
  //       setRoles(
  //         response.data.result.map((row: RoleData, index: number) => ({
  //           id: index,
  //           ...row,
  //         }))
  //       );
  //     }
  //   } catch (error) {
  //     console.error('Error fetching roles:', error);
  //   }
  // };

  // Fetch assigned roles
  // const fetchAssignedRoles = async () => {
  //   if (!formData.userId) return;

  //   try {
  //     const response = await axios.get(
  //       `${baseUrl}Users/GetAssignedRolesByEmpId?empId=${formData.userId}`
  //     );
  //     if (response.data && response.data.result) {
  //       setInitialRows(
  //         response.data.result.map((row: AssignedRoleData, index: number) => ({
  //           id: index,
  //           ...row,
  //         }))
  //       );
  //     }
  //   } catch (error) {
  //     console.error('Error fetching assigned roles:', error);
  //   }
  // };

  // Initial data loading
  // useEffect(() => {
  //   refetchRoles();
  //   fetchAssignedRoles();
  // }, [formData.userId]);

  // Handle form field changes
  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData({ ...formData, [name]: value });
  };

  // Handle form submission
  const handleSave = async () => {
    setLoading(true);
    try {
      // Prepare data for API
      const payload = {
        ...formData,
        roleId: Number(formData.roleId),
      };

      // Make the API call
      const response = await axios.post(`${baseUrl}Users/AssignUserRole`, payload);

      // Reset form after successful save
      setFormData({
        userRoleId: 0,
        userId: userData?.userId,
        roleId: '',
        // startDate: '',
        // endDate: '',
        isMainRole: '',
        enabled: '',
        showAllOrders: '',
        createdOn: new Date().toISOString(),
        createdBy: user?.userId,
        updatedOn: new Date().toISOString(),
        updatedBy: user?.userId,
      });

      // Refresh data
      // fetchAssignedRoles();
      refetchRoles();
      setIsEdit(false);
    } catch (error) {
      console.error('Error saving data:', error);
    } finally {
      setLoading(false);
    }
  };

  // Data grid columns configuration
  const columns = [
    {
      field: 'userName',
      headerName: 'User Name',
      flex: 1,
    },
    {
      field: 'roleName',
      headerName: 'Role',
      flex: 1,
    },
    // {
    //   field: 'startDate',
    //   headerName: 'Start Date',
    //   flex: 1,
    //   valueFormatter: (params: any) => {
    //     if (!params.value) return '';
    //     const date = new Date(params.value);
    //     return date.toLocaleDateString('en-GB', {
    //       day: 'numeric',
    //       month: 'short',
    //       year: '2-digit',
    //     });
    //   },
    // },
    // {
    //   field: 'endDate',
    //   headerName: 'End Date',
    //   flex: 1,
    //   valueFormatter: (params: any) => {
    //     if (!params.value) return '';
    //     const date = new Date(params.value);
    //     return date.toLocaleDateString('en-GB', {
    //       day: 'numeric',
    //       month: 'short',
    //       year: '2-digit',
    //     });
    //   },
    // },
    {
      field: 'isMainRole',
      headerName: 'Is Main Role',
      flex: 1,
    },
    {
      field: 'enabled',
      headerName: 'Enabled',
      flex: 1,
    },
    {
      field: 'showAllOrders',
      headerName: 'Show All Orders',
      flex: 1,
    },
  ];

  const fileName = `assignedUserRoles${new Date().toISOString()}`;

  return (
    <Box sx={{ width: '100%', typography: 'body1', paddingTop: 2 }}>
      {/* Role Assignment Form */}
      <Card variant="outlined">
        <Grid container spacing={1} width="inherit" sx={{ paddingY: 2, paddingX: 2 }}>
          <Grid item xs={12} md={2}>
            <TextField
              label="User Name"
              fullWidth
              size="small"
              name="userName"
              value={userData?.userName}
              required
              disabled
            />
          </Grid>
          <Grid item xs={12} md={2}>
            <TextField
              fullWidth
              select
              label="Role"
              name="roleId"
              value={formData.roleId}
              onChange={handleChange}
              size="small"
            >
              {roles.map((option) => (
                <MenuItem key={option.roleId} value={option.roleId}>
                  {option.roleName}
                </MenuItem>
              ))}
            </TextField>
          </Grid>
          {/* <Grid item xs={12} md={2}>
            <TextField
              size="small"
              type="date"
              label="Start Date"
              name="startDate"
              value={formData.startDate}
              onChange={handleChange}
              fullWidth
              focused
            />
          </Grid>
          <Grid item xs={12} md={2}>
            <TextField
              size="small"
              type="date"
              label="End Date"
              name="endDate"
              value={formData.endDate}
              onChange={handleChange}
              fullWidth
              focused
            />
          </Grid> */}
          <Grid item xs={12} md={2}>
            <TextField
              fullWidth
              select
              label="Is Main Role"
              name="isMainRole"
              value={formData.isMainRole}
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
          <Grid item xs={12} md={2}>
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
          <Grid item xs={12} md={2}>
            <TextField
              fullWidth
              select
              label="Show All Orders"
              name="showAllOrders"
              value={formData.showAllOrders}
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
          <Grid item xs={12} textAlign="right">
            <Button variant="contained" size="small" onClick={handleSave} disabled={loading}>
              {loading ? <CircularProgress sx={{ color: '#ffffff' }} size={24} /> : 'Save'}
            </Button>
          </Grid>
        </Grid>
      </Card>

      {/* Divider */}
      {/* <Divider color="#cc8587" sx={{ height: 1, width: '100%', mt: 2 }} /> */}
      <Divider color="#000000" sx={{ height: 1, width: '100%', my: 2 }} />

      <Grid container spacing={2} width="inherit" sx={{ paddingY: 2, paddingX: 2 }}>
        <Grid item xs={12}>
          <ReuseableDataGrid
            initialRows={initialRows}
            iColumns={columns}
            // disableDelete={true}
            hideDelete
            setInitialData={setInitialData}
            setIsEdit={setIsEdit}
            // fileName={fileName}
          />
        </Grid>
      </Grid>
      {/* View User Roles Table */}
      {/* <Card variant="outlined">
        <CardHeader
          className="css-4rfrnx-MuiCardHeader-root"
          avatar={<VisibilityOutlinedIcon />}
          title="View User Roles "
          titleTypographyProps={{ style: { color: 'white' } }}
        />
        
      </Card> */}
    </Box>
  );
};

export default AssignUserRoles;
