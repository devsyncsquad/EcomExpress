import { Helmet } from 'react-helmet-async';

import { CONFIG } from 'src/config-global';

import { UserView } from 'src/sections/user/view';
// import { CatalogView } from 'src/sections/catalog/view';
import { StoreView } from 'src/sections/store/view';

// ----------------------------------------------------------------------

export default function Page() {
  return (
    <>
      <Helmet>
        <title> {`Stores - ${CONFIG.appName}`}</title>
      </Helmet>

      <StoreView />
    </>
  );
}
