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
  DialogContentText,
  DialogTitle,
  Typography,
  Card,
  CardHeader,
  Autocomplete,
  Chip,
  Checkbox,
} from '@mui/material';
import { Iconify } from 'src/components/iconify';
import { useGetUsersListQuery } from 'src/store/api/userManagement';
import { useGetStoresListQuery, type Store } from 'src/store/api/storesApi';
import ReuseableDataGrid from 'src/components/ReuseableDataGrid';
// import { useUser } from 'context/User';
import { useAuth } from 'src/contexts/auth-context';
import AssignUserRoles from './AssignUserRoles';
import { getApiBaseUrl } from 'src/utils/api-config';
// import AssignUserRole from 'components/Users/AssignUserRole';
const baseUrl = getApiBaseUrl();
// Type definitions
interface UserFormData {
  Id: number;
  userId: number;
  firstName: string;
  lastName: string;
  userName: string;
  passwordHash: string;
  isActive: string;
  email: string;
  // appId: number;
  userStoreList: Array<number>;
  createdOn: string;
  createdBy: number;
  lastUpdatedOn: string;
  lastUpdatedBy: number;
}

interface UserRowData {
  id: number;
  userId: number;
  firstName: string;
  lastName: string;
  userName: string;
  passwordHash: string;
  isActive: string;
  [key: string]: any; // For any additional properties
}

interface Option {
  value: string;
  label: string;
}

export default function Users() {
  // const { user } = useUser();
  const { user } = useAuth();
  const [initialData, setInitialData] = useState<UserRowData | null>(null);
  const [isEdit, setIsEdit] = useState(false);
  const [formData, setFormData] = useState<UserFormData>({
    Id: 0,
    userId: 0,
    firstName: '',
    lastName: '',
    userName: '',
    passwordHash: '',
    isActive: '',
    userStoreList: [],
    email: '',
    // appId: user?.appId || 0,
    createdOn: new Date().toISOString(),
    createdBy: user?.userId || 0,
    lastUpdatedOn: new Date().toISOString(),
    lastUpdatedBy: user?.userId || 0,
  });
  const {
    data: users,
    error: errorUsers,
    isLoading: isLoadingUsers,
    refetch: refetchUsers,
  } = useGetUsersListQuery();
  const options: Option[] = [
    { value: 'Y', label: 'Yes' },
    { value: 'N', label: 'No' },
  ];

  const [initialRows, setInitialRows] = useState<UserRowData[]>([]);
  const [accordionExpanded, setAccordionExpanded] = useState(false);
  const [loading, setLoading] = useState(false);
  const [open, setOpen] = useState(false);
  const [storesList, setStoresList] = useState<any[]>([]);

  console.log('formData', formData);
  const [userData, setUserData] = useState<UserRowData | null>(null);

  const { data: storesData, refetch: refetchStores } = useGetStoresListQuery();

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

  useEffect(() => {
    if (users?.result) {
      setInitialRows(
        users.result.map((row: any, index: number) => ({
          id: index,
          ...row,
        }))
      );
    }
  }, [users, refetchUsers]);

  useEffect(() => {
    if (initialData) {
      setFormData({
        Id: initialData.id || 0,
        userId: initialData.userId || 0,
        firstName: initialData.firstName || '',
        lastName: initialData.lastName || '',
        userName: initialData.userName || '',
        passwordHash: initialData.passwordHash || '',
        isActive: initialData.isActive || '',
        userStoreList: initialData.userStoreList || [],
        email: initialData.email || '',
        // appId: initialData.appId || user?.appId || 0,
        createdOn: initialData.createdOn || new Date().toISOString(),
        createdBy: initialData.createdBy || user?.userId || 0,
        lastUpdatedOn: new Date().toISOString(),
        lastUpdatedBy: user?.userId || 0,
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
      const response = await axios.post(`${baseUrl}/UserManagement/SaveUsers`, formData);
      // Reset form after successful save
      setFormData({
        Id: 0,
        userId: 0,
        firstName: '',
        lastName: '',
        userName: '',
        passwordHash: '',
        isActive: '',
        userStoreList: [],
        email: '',
        // appId: user?.appId || 0,
        createdOn: new Date().toISOString(),
        createdBy: user?.userId || 0,
        lastUpdatedOn: new Date().toISOString(),
        lastUpdatedBy: user?.userId || 0,
      });
      refetchUsers();
      setIsEdit(false);
    } catch (error) {
      console.error('Error saving data:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleClickOpen = (data: UserRowData) => {
    setUserData(data);
    setOpen(true);
  };

  const handleClose = () => {
    setOpen(false);
  };

  const columns = [
    {
      field: 'userId',
      headerName: 'Employee Id',
      flex: 0.1,
    },
    {
      field: 'firstName',
      headerName: 'First Name',
      flex: 1,
    },
    {
      field: 'lastName',
      headerName: 'Last Name',
      flex: 1,
    },
    {
      field: 'userName',
      headerName: 'User Name',
      flex: 1,
    },
    {
      field: 'passwordHash',
      headerName: 'Password',
      flex: 1,
    },
    {
      field: 'isActive',
      headerName: 'Is Active',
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
      field: 'AssignRole',
      headerName: 'Assign Role',
      renderCell: (params: { row: UserRowData }) => (
        <div style={{ display: 'flex', justifyContent: 'space-around' }}>
          <IconButton color="primary" onClick={() => handleClickOpen(params.row)}>
            {/* <PersonAddAlt1OutlinedIcon /> */}
            <Iconify icon="mingcute:user-add-2-line" />{' '}
          </IconButton>
        </div>
      ),
    },
  ];

  return (
    // <MainCard
    //   style={{
    //     borderWidth: 1,
    //     borderStyle: 'dotted',
    //     borderColor: '#a11f23',
    //     width: 'auto',
    //     maxHeight: { xs: '80vh', md: 'auto' },
    //     overflow: 'auto',
    //   }}
    // >
    <Box sx={{ width: '100%', typography: 'body1' }}>
      <Card variant="elevation">
        <CardHeader
          // className="css-4rfrnx-MuiCardHeader-root"
          title="Add User"
          titleTypographyProps={{ style: { color: '#1976d2' } }}
        />
        <Grid container spacing={1} width="Inherit" sx={{ paddingY: 2, paddingX: 2 }}>
          <Grid item xs={12} md={3}>
            <TextField
              label="Employee ID"
              fullWidth
              // size="small"
              type="number"
              name="userId"
              onChange={handleChange}
              value={formData.userId}
              required
              disabled={isEdit}
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              label="First Name"
              fullWidth
              // size="small"
              name="firstName"
              onChange={handleChange}
              value={formData.firstName}
              required
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              label="Last Name"
              fullWidth
              // size="small"
              name="lastName"
              onChange={handleChange}
              value={formData.lastName}
              required
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              label="User Name"
              fullWidth
              // size="small"
              name="userName"
              onChange={handleChange}
              value={formData.userName}
              required
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              label="passwordHash"
              fullWidth
              // size="small"
              name="passwordHash"
              onChange={handleChange}
              value={formData.passwordHash}
              required
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              fullWidth
              select
              label="Is Active"
              name="isActive"
              value={formData.isActive}
              onChange={handleChange}
              // size="small"
            >
              {options.map((option) => (
                <MenuItem key={option.value} value={option.value}>
                  {option.label}
                </MenuItem>
              ))}
            </TextField>
          </Grid>
          <Grid item xs={12} md={6}>
            <Autocomplete
              multiple
              limitTags={1}
              disableCloseOnSelect
              options={storesList}
              getOptionLabel={(option) => option.storeName}
              value={
                formData.userStoreList
                  .map((storeId) => storesList.find((store) => store.storeId === storeId))
                  .filter(Boolean) as Store[]
              }
              onChange={(event, newValue) => {
                const selectedIds = newValue.map((store) => store.storeId);
                setFormData((prev) => ({
                  ...prev,
                  userStoreList: selectedIds,
                }));
              }}
              renderOption={(props, option, { selected }) => (
                <li {...props}>
                  <Checkbox
                    icon={<Iconify icon="mingcute:check-2-line" />}
                    checkedIcon={<Iconify icon="mingcute:check-2-line" />}
                    checked={selected}
                  />
                  {option.storeName}
                </li>
              )}
              // renderOption={(props, option, { selected }) => {
              //   const { key, ...optionProps } = props;
              //   return (
              //     <li key={key} {...optionProps}>
              //       <Checkbox
              //         icon={<Iconify icon="mingcute:check-2-line" />}
              //         checkedIcon={<Iconify icon="mingcute:check-2-line" />}
              //         // style={{ marginRight: 8 }}
              //         checked={selected}
              //       />
              //       {option.storeName}
              //     </li>
              //   );
              // }}
              renderInput={(params) => (
                <TextField {...params} label="Select Stores" variant="outlined" />
              )}
            />
          </Grid>
          <Grid item xs={12} textAlign="right" sx={{ mt: 2 }}>
            <Button variant="contained" size="small" onClick={handleSave} disabled={loading}>
              {loading ? <CircularProgress sx={{ color: '#ffffff' }} size={24} /> : 'Save'}
            </Button>
          </Grid>
          {/* <Grid item xs={12}> */}
          <Divider color="#000000" sx={{ height: 1, width: '100%', my: 2 }} />
          {/* </Grid> */}
          {/* <Grid container spacing={2} width="Inherit" sx={{ paddingY: 2, paddingX: 2 }}> */}
          <Grid item xs={12}>
            <ReuseableDataGrid
              initialRows={initialRows}
              iColumns={columns}
              disableDelete
              hideDelete
              setInitialData={setInitialData}
              setIsEdit={setIsEdit}
            />
            <Dialog open={open} onClose={handleClose} fullWidth maxWidth="lg">
              <DialogTitle
                sx={{
                  backgroundColor: '#1f62a1',
                  color: '#ffffff',
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'center',
                }}
              >
                <Typography variant="h6" component="div" color="#ffffff">
                  Assign Role
                </Typography>
                <IconButton onClick={handleClose} sx={{ color: '#ffffff' }}>
                  {/* <CloseIcon /> */}
                  <Iconify icon="mingcute:xrp-fill" />
                </IconButton>
              </DialogTitle>
              <DialogContent>
                {/* <DialogContentText id="alert-dialog-slide-description"></DialogContentText> */}
                <AssignUserRoles userData={userData} refetchUsers={refetchUsers} />
              </DialogContent>
            </Dialog>
          </Grid>
          {/* </Grid> */}
        </Grid>
      </Card>
      {/* <Card variant="outlined">
        <CardHeader
          className="css-4rfrnx-MuiCardHeader-root"
          avatar={<Iconify icon="mingcute:eye-2-line" />}
          title="View Users"
          titleTypographyProps={{ style: { color: 'blue' } }}
        />
      </Card> */}
    </Box>
    // </MainCard>
  );
}
