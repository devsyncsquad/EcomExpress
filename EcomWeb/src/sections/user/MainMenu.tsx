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
  Tab,
  Card,
  CardHeader,
  FormControl,
} from '@mui/material';
// import MainCard from 'ui-component/cards/MainCard';
import { TabContext, TabList, TabPanel } from '@mui/lab';
// import MenuIcon from '@mui/icons-material/Menu';
// import MenuOpenIcon from '@mui/icons-material/MenuOpen';
// import GroupRoundedIcon from '@mui/icons-material/GroupRounded';
// import AssignmentIndIcon from '@mui/icons-material/AssignmentInd';

// import { useGetMainMenuListQuery } from 'api/store/Apis/userManagementApi';
// import VisibilityOutlinedIcon from '@mui/icons-material/VisibilityOutlined';
import ReuseableDataGrid from 'src/components/ReuseableDataGrid';
import { Iconify } from 'src/components/iconify';
import SubMenu from './SubMenu';
// import Roles from './Roles';
import Roles from './Roles';
// import Users from './Users';
import Users from './CreateUser';
// import AssignSubMenu from './AssignSubMenu';

// const baseUrl = import.meta.env.VITE_APP_API_BASE_URL;

// Type definitions
interface MainMenuFormData {
  mainMenuId: number;
  // appId: number;
  mainMenuDesc: string;
  orderNo: string;
  enabled: string;
  icon: string;
  createdOn: string;
  // createdBy: number;
  lastUpdatedOn: string;
  // lastUpdatedBy: number;
}

interface MainMenuRowData {
  id: number;
  mainMenuId: number;
  mainMenuDesc: string;
  orderNo: string;
  enabled: string;
  icon: string;
  [key: string]: any; // For any additional properties
}

interface Option {
  value: string;
  label: string;
}

export default function MainMenu() {
  // const { user } = useUser();
  const [initialData, setInitialData] = useState<MainMenuRowData | null>(null);
  const [isEdit, setIsEdit] = useState(false);
  const [formData, setFormData] = useState<MainMenuFormData>({
    mainMenuId: 0,
    // appId: user?.appId || 0,
    mainMenuDesc: '',
    orderNo: '',
    enabled: '',
    icon: '',
    createdOn: new Date().toISOString(),
    // createdBy: user?.empId || 0,
    lastUpdatedOn: new Date().toISOString(),
    // lastUpdatedBy: user?.empId || 0,
  });

  const options: Option[] = [
    { value: 'Yes', label: 'Yes' },
    { value: 'No', label: 'No' },
  ];

  const [value, setValue] = useState('1');
  const handleChangeTabs = (event: React.SyntheticEvent, newValue: string) => {
    setValue(newValue);
  };

  const [initialRows, setInitialRows] = useState<MainMenuRowData[]>([]);
  const [loading, setLoading] = useState(false);

  // const { data: mainMenuData, refetch } = useGetMainMenuListQuery();

  // useEffect(() => {
  //   if (mainMenuData?.result) {
  //     setInitialRows(
  //       mainMenuData.result.map((row: any, index: number) => ({
  //         id: index,
  //         ...row,
  //       }))
  //     );
  //   }
  // }, [mainMenuData]);

  useEffect(() => {
    if (initialData) {
      setFormData({
        mainMenuId: initialData.mainMenuId || 0,
        // appId: initialData.appId || user?.appId || 0,
        mainMenuDesc: initialData.mainMenuDesc || '',
        orderNo: initialData.orderNo || '',
        enabled: initialData.enabled || '',
        icon: initialData.icon || '',
        createdOn: initialData.createdOn || new Date().toISOString(),
        // createdBy: initialData.createdBy || user?.empId || 0,
        lastUpdatedOn: new Date().toISOString(),
        // lastUpdatedBy: user?.empId || 0,
      });
    }
  }, [initialData]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value: inputValue } = e.target; // Renamed 'value' to 'inputValue'
    setFormData((prev) => ({ ...prev, [name]: inputValue }));
  };

  const handleSave = async () => {
    // setLoading(true);
    // try {
    //   const response = await axios.post(`${baseUrl}Menu/SaveMainMenu`, formData);
    //   // Reset form after successful save
    //   setFormData({
    //     mainMenuId: 0,
    //     mainMenuDesc: '',
    //     orderNo: '',
    //     enabled: '',
    //     icon: '',
    //     // appId: user?.appId || 0,
    //     createdOn: new Date().toISOString(),
    //     // createdBy: user?.empId || 0,
    //     lastUpdatedOn: new Date().toISOString(),
    //     // lastUpdatedBy: user?.empId || 0,
    //   });
    //   // refetch();
    //   setIsEdit(false);
    // } catch (error) {
    //   console.error('Error saving data:', error);
    // } finally {
    //   setLoading(false);
    // }
  };

  const columns = [
    {
      field: 'mainMenuDesc',
      headerName: 'MainMenu',
      flex: 1,
    },
    {
      field: 'orderNo',
      headerName: 'Order No.',
      flex: 1,
    },
    {
      field: 'icon',
      headerName: 'icon',
      flex: 1,
    },
    {
      field: 'enabled',
      headerName: 'Enabled',
      flex: 1,
    },
  ];

  return (
    // <Card
    //   sx={{
    //     borderWidth: 1,
    //     borderStyle: 'dotted',
    //     borderColor: '#a11f23',
    //     width: 'auto',
    //     maxHeight: { xs: '80vh', md: 'auto' },
    //     overflow: 'auto',
    //   }}
    // >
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
            {/* <Tab
              icon={<Iconify icon="mingcute:menu-line" />}
              label="Add Main Menu"
              value="1"
              iconPosition="start"
              sx={(theme) => ({
                '& .MuiTouchRipple-child': {
                  backgroundColor: `${theme.palette.primary.main} !important`,
                },
              })}
            /> */}
            <Tab
              icon={<Iconify icon="mingcute:list-expansion-line" />}
              label="Add  Menus"
              value="1"
              iconPosition="start"
              sx={(theme) => ({
                '& .MuiTouchRipple-child': {
                  backgroundColor: `${theme.palette.primary.main} !important`,
                },
              })}
            />
            <Tab
              icon={<Iconify icon="mingcute:user-follow-2-line" />}
              iconPosition="start"
              label="Roles"
              value="2"
              sx={(theme) => ({
                '& .MuiTouchRipple-child': {
                  backgroundColor: `${theme.palette.primary.main} !important`,
                },
              })}
            />
            <Tab
              icon={<Iconify icon="mingcute:user-add-2-line" />}
              iconPosition="start"
              label="Users"
              value="3"
              sx={(theme) => ({
                '& .MuiTouchRipple-child': {
                  backgroundColor: `${theme.palette.primary.main} !important`,
                },
              })}
            />
            <Tab
              icon={<Iconify icon="mingcute:xrp-fill" />}
              iconPosition="start"
              label="Assign Menus"
              value="4"
              sx={(theme) => ({
                '& .MuiTouchRipple-child': {
                  backgroundColor: `${theme.palette.primary.main} !important`,
                },
              })}
            />
          </TabList>
        </Box>

        {/* <TabPanel value="1">
          <Card variant="elevation">
            <CardHeader
              className="css-4rfrnx-MuiCardHeader-root"
              title="Add Main Menu"
              titleTypographyProps={{ style: { color: '#1976d2' } }}
            />
            <Grid container spacing={1} width="Inherit" sx={{ paddingY: 2, paddingX: 2 }}>
              <Grid item xs={12} md={3}>
                <TextField
                  label="MainMenu Description"
                  fullWidth
                  size="small"
                  name="mainMenuDesc"
                  onChange={handleChange}
                  value={formData.mainMenuDesc}
                  required
                  disabled={isEdit}
                />
              </Grid>
              <Grid item xs={12} md={3}>
                <TextField
                  label="Order No."
                  fullWidth
                  size="small"
                  name="orderNo"
                  onChange={handleChange}
                  value={formData.orderNo}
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
                </TabPanel> */}
        <TabPanel value="1">
          <SubMenu />
        </TabPanel>
        <TabPanel value="2">
          <Roles />
        </TabPanel>
        <TabPanel value="3">
          <Users />
        </TabPanel>
        <TabPanel value="4">{/* <AssignSubMenu /> */}</TabPanel>
      </TabContext>
    </Box>
    // <Card/>
  );
}
