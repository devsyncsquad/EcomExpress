import { Helmet } from 'react-helmet-async';

import { CONFIG } from 'src/config-global';

import { UserView } from 'src/sections/user/view';
// import { StoreView } from 'src/sections/store/view';
import { OrdersManagement } from 'src/sections/ordersManagement/view';

// ----------------------------------------------------------------------

export default function Page() {
  return (
    <>
      <Helmet>
        <title> {`Stores - ${CONFIG.appName}`}</title>
      </Helmet>

      <OrdersManagement />
    </>
  );
}
