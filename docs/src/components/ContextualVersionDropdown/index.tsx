import type { ComponentProps, ReactNode } from 'react';
import { useActivePlugin } from '@docusaurus/plugin-content-docs/client';
import DocsVersionDropdownNavbarItem from '@theme/NavbarItem/DocsVersionDropdownNavbarItem';

type Props = Omit<ComponentProps<typeof DocsVersionDropdownNavbarItem>, 'docsPluginId'>;

// One version dropdown for two versioned sections: it lists the versions of the section the page
// belongs to (Docs or API), and the Docs versions on pages outside both.
// A custom navbar item type skips the theme's config validation, so it gets none of the defaults
// the built-in docsVersionDropdown has; supply them here.
export default function ContextualVersionDropdown({
  dropdownItemsBefore = [],
  dropdownItemsAfter = [],
  ...props
}: Partial<Props>): ReactNode {
  const activePlugin = useActivePlugin({ failfast: false });
  return (
    <DocsVersionDropdownNavbarItem
      {...(props as Props)}
      dropdownItemsBefore={dropdownItemsBefore}
      dropdownItemsAfter={dropdownItemsAfter}
      docsPluginId={activePlugin?.pluginId ?? 'default'}
    />
  );
}
