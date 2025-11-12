import * as React from 'react';
import axios from 'axios';
import { useState, useRef } from 'react';
import {
  DataGrid,
  GridToolbarContainer,
  GridToolbarColumnsButton,
  GridToolbarExport,
  GridToolbarQuickFilter,
  useGridApiRef,
  GridColDef,
  GridRowsProp,
} from '@mui/x-data-grid';
import {
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogContentText,
  DialogTitle,
  IconButton,
  ButtonGroup,
  Typography,
  Box,
} from '@mui/material';
import { Iconify } from './iconify';

interface ReuseableDataGridProps {
  iColumns: GridColDef[];
  initialRows: GridRowsProp;
  setInitialData?: (data: GridRowsProp | any) => void;
  deleteApi?: string;
  deleteBy?: string;
  refetch?: () => void;
  setAccordionExpanded?: (expanded: boolean) => void;
  getCellClassName?: (params: any) => string;
  disableEdit?: boolean;
  disableDelete?: boolean;
  setIsEdit?: (isEdit: boolean) => void;
  checkboxSelection?: boolean;
  onRowSelectionModelChange?: (selectionModel: any) => void;
  hideAction?: boolean;
  hideDelete?: boolean;
  setOpenI?: (data: GridRowsProp | any) => void;
}

const ReuseableDataGrid: React.FC<ReuseableDataGridProps> = ({
  iColumns,
  initialRows,
  setInitialData,
  setOpenI,
  deleteApi,
  deleteBy,
  refetch,
  setAccordionExpanded,
  getCellClassName,
  disableEdit,
  disableDelete,
  setIsEdit,
  checkboxSelection,
  onRowSelectionModelChange,
  hideAction,
  hideDelete,
}) => {
  const apiRef = useGridApiRef();
  const [open, setOpen] = useState(false);
  const [deleteId, setDeleteId] = useState<number | null>(null);
  const componentRef = useRef<HTMLDivElement>(null);

  const handleClickOpen = (id: number) => {
    setDeleteId(id);
    setOpen(true);
  };

  const handleClose = () => {
    setOpen(false);
    setDeleteId(null);
  };

  const handleEdit = (row: any) => {
    window.scrollTo({ top: 100, behavior: 'smooth' });
    if (row.embroideryIdDet) {
      const additionalArray = row.additional
        ? row.additional.split(',').map((item: string) => item.trim())
        : [];
      setInitialData?.({ ...row, additional: additionalArray });
    } else {
      setAccordionExpanded?.(true);
      setIsEdit?.(true);
      setInitialData?.(row);
      setOpenI?.(true);
    }
  };

  const handleDelete = async () => {
    if (!deleteApi || deleteId === null) return;
    try {
      await axios.delete(`${deleteApi}${deleteId}`);
      refetch?.();
    } catch (error) {
      console.error('Error deleting data:', error);
    }
    handleClose();
  };

  // Custom rendering for status cells
  const renderStatusCell = (params: any) => {
    const value = params.value?.toString().toLowerCase();

    let backgroundColor = '#e8f5e9'; // Default light green for active
    let textColor = '#388e3c'; // Default text color for active

    if (value === 'inactive') {
      backgroundColor = '#fff8e1'; // Light yellow for inactive
      textColor = '#ffa000'; // Amber text
    } else if (value === 'pending') {
      backgroundColor = '#fff8e1'; // Light yellow for pending
      textColor = '#ffa000'; // Amber text
    } else if (value === 'banned') {
      backgroundColor = '#ffebee'; // Light red for banned
      textColor = '#d32f2f'; // Red text
    }

    return (
      <div
        style={{
          backgroundColor,
          borderRadius: '16px',
          padding: '4px 12px',
          display: 'inline-block',
          textAlign: 'center',
          minWidth: '80px',
          marginTop: 10,
        }}
      >
        <Typography variant="body2" style={{ color: textColor, fontWeight: 500 }}>
          {params.value}
        </Typography>
      </div>
    );
  };

  // Custom rendering for action buttons
  const renderActionCell = (params: any) => (
    <ButtonGroup size="small" variant="text" sx={{ mt: 1 }}>
      <IconButton
        aria-label="Edit"
        onClick={() => handleEdit(params.row)}
        disabled={disableEdit}
        sx={{ color: '#1976d2' }}
      >
        <Iconify icon="eva:edit-outline" />
      </IconButton>
      {!hideDelete ? (
        <IconButton
          aria-label="Delete"
          onClick={() => handleClickOpen(params.row[deleteBy || 'id'])}
          disabled={disableDelete}
          sx={{ color: '#d32f2f' }}
        >
          <Iconify icon="eva:trash-outline" />
        </IconButton>
      ) : undefined}
    </ButtonGroup>
  );
  // Enhanced columns with consistent styling
  const enhancedColumns: GridColDef[] = iColumns.map((column) => ({
    ...column,
    // flex: column.flex || 1,
    minWidth: column.minWidth || 100,
    ...(column.field === 'status' && {
      renderCell: renderStatusCell,
      align: 'center',
      headerAlign: 'center',
    }),
    headerClassName: 'data-grid-header',
  }));

  const columns: GridColDef[] = [
    ...enhancedColumns,
    !hideAction
      ? {
          field: 'Actions',
          headerName: 'Actions',
          // minWidth: 100,
          // flex: 0.5,
          // headerAlign: 'center',
          // align: 'center',
          renderCell: renderActionCell,
          // headerClassName: 'data-grid-header',
        }
      : undefined,
  ].filter((column): column is GridColDef => column !== undefined);

  const EditToolbar = () => (
    <GridToolbarContainer
      sx={{
        justifyContent: 'space-between',
        padding: '8px 16px',
        borderBottom: '1px solid #f0f0f0',
      }}
    >
      <div>
        <Box
          component="span"
          sx={{
            color: 'text.primary',
            textTransform: 'none',
            fontSize: '14px',
          }}
        >
          <GridToolbarColumnsButton />
        </Box>
        <Box
          component="span"
          sx={{
            color: 'text.primary',
            textTransform: 'none',
            fontSize: '14px',
          }}
        >
          <GridToolbarExport printOptions={{ disableToolbarButton: true }} />
        </Box>
      </div>
      <GridToolbarQuickFilter
        sx={{
          '.MuiInputBase-root': {
            borderRadius: '8px',
            backgroundColor: '#f5f5f5',
          },
        }}
        placeholder="Search..."
      />
    </GridToolbarContainer>
  );
  const minHeight = 200;
  const maxHeight = 700;
  return (
    <div style={{ width: '100%', position: 'relative' }}>
      <div
        style={{
          width: '100%',
          display: 'flex',
          flexDirection: 'column',
          maxHeight,
          minHeight,
        }}
      >
        <DataGrid
          rows={initialRows}
          columns={columns}
          apiRef={apiRef}
          ref={componentRef}
          checkboxSelection={checkboxSelection}
          getCellClassName={getCellClassName}
          onRowSelectionModelChange={onRowSelectionModelChange}
          slots={{ toolbar: EditToolbar }}
          // autoHeight
          disableRowSelectionOnClick
          rowHeight={56} // Set a consistent row height
          // initialState={{
          //   pagination: {
          //     paginationModel: { pageSize: 5, page: 0 },
          //   },
          // }}
          // pageSizeOptions={[5, 10, 25, 100]}
          sx={
            {
              // fontFamily: '"Inter", "Roboto", "Helvetica", "Arial", sans-serif',
              // fontSize: '14px',
              // border: 'none',
              // '& .MuiDataGrid-root': {
              //   border: 'none',
              // },
              // '& .MuiDataGrid-withBorderColor': {
              //   borderColor: 'transparent',
              // },
              // '& .MuiDataGrid-footerContainer': {
              //   borderTop: 'none',
              // },
              // '& .MuiDataGrid-columnHeaders': {
              //   backgroundColor: 'transparent',
              //   borderBottom: '1px solid #f0f0f0',
              //   fontWeight: 600,
              //   fontSize: '13px',
              //   color: 'text.secondary',
              //   height: '56px', // Set a consistent height
              // },
              // '& .MuiDataGrid-iconSeparator': {
              //   display: 'none',
              // },
              // '& .MuiDataGrid-columnHeaderTitleContainer': {
              //   padding: '0 16px',
              //   display: 'flex',
              //   alignItems: 'center',
              //   justifyContent: 'flex-start',
              // },
              // '& .MuiDataGrid-cell': {
              //   // borderBottom: '1px solid #f5f5f5',
              //   padding: '0 16px',
              //   display: 'flex',
              //   alignItems: 'center', // This centers content vertically
              //   height: '100% !important', // Force the cell to use the full height
              // },
              // '& .MuiDataGrid-columnSeparator': {
              //   visibility: 'visible', // This makes the separator visible
              //   color: '#b81111', // Light color for the separator
              // },
              // '& .MuiDataGrid-cellContent': {
              //   display: 'flex',
              //   alignItems: 'center',
              //   whiteSpace: 'normal',
              //   lineHeight: '1.5',
              // },
              // '& .MuiDataGrid-columnHeaderTitle': {
              //   fontWeight: 600,
              //   color: 'text.secondary',
              // },
              // '& .MuiDataGrid-row': {
              //   '&:hover': {
              //     backgroundColor: '#f8f9fa',
              //   },
              //   minHeight: '56px !important', // Ensure minimum height is applied
              //   maxHeight: 'none !important', // Prevent maximum height limitation
              // },
              // '& .MuiCheckbox-root': {
              //   color: '#bdbdbd',
              //   '&.Mui-checked': {
              //     color: 'primary.main',
              //   },
              // },
              // '& .MuiDataGrid-toolbarContainer': {
              //   padding: 0,
              // },
              // '& .MuiDataGrid-cell:focus, & .MuiDataGrid-cell:focus-within': {
              //   outline: 'none',
              // },
              // '& .MuiDataGrid-columnHeader:focus, & .MuiDataGrid-columnHeader:focus-within': {
              //   outline: 'none',
              // },
              // // Add specific styles for selected rows
              // '& .MuiDataGrid-row.Mui-selected': {
              //   backgroundColor: 'rgba(25, 118, 210, 0.08)',
              //   '&:hover': {
              //     backgroundColor: 'rgba(25, 118, 210, 0.12)',
              //   },
              // },
            }
          }
        />
        <Dialog
          open={open}
          onClose={handleClose}
          aria-labelledby="alert-dialog-title"
          aria-describedby="alert-dialog-description"
          PaperProps={{
            sx: {
              borderRadius: '12px',
              padding: '8px',
            },
          }}
        >
          <DialogTitle id="alert-dialog-title">
            <Typography variant="h6" component="div">
              Confirm Delete
            </Typography>
          </DialogTitle>
          <DialogContent>
            <DialogContentText id="alert-dialog-description">
              Are you sure you want to delete this item?
            </DialogContentText>
          </DialogContent>
          <DialogActions>
            <Button
              onClick={handleClose}
              sx={{
                textTransform: 'none',
                fontWeight: 500,
                color: 'text.secondary',
              }}
            >
              Cancel
            </Button>
            <Button
              onClick={handleDelete}
              autoFocus
              variant="contained"
              color="error"
              sx={{
                textTransform: 'none',
                fontWeight: 500,
                borderRadius: '8px',
              }}
            >
              Confirm
            </Button>
          </DialogActions>
        </Dialog>
      </div>
    </div>
  );
};

export default ReuseableDataGrid;
