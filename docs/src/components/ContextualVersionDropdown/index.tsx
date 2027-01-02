import type { ComponentProps, MouseEvent, ReactNode } from 'react';
import {
  useActiveDocContext,
  useActivePlugin,
  useDocsPreferredVersion,
  useDocsVersionCandidates,
  useVersions,
} from '@docusaurus/plugin-content-docs/client';
import { useHistorySelector } from '@docusaurus/theme-common';
import DropdownNavbarItem from '@theme/NavbarItem/DropdownNavbarItem';

type Props = Omit<ComponentProps<typeof DropdownNavbarItem>, 'items' | 'label' | 'to'>;

// One version dropdown for two versioned sections: it lists the versions of the section the page
// belongs to (Docs or API), and the Docs versions on pages outside both.
// Unlike the built-in docsVersionDropdown it never takes the reader somewhere else: the button
// only opens the list, and outside Docs and API picking a version just remembers it. Inside them
// it still shows the same page in the picked version.
export default function ContextualVersionDropdown(props: Props): ReactNode {
  const activePlugin = useActivePlugin({ failfast: false });
  const pluginId = activePlugin?.pluginId ?? 'default';

  const versions = useVersions(pluginId);
  const [displayed] = useDocsVersionCandidates(pluginId);
  const { alternateDocVersions } = useActiveDocContext(pluginId);
  const { savePreferredVersionName } = useDocsPreferredVersion(pluginId);
  const search = useHistorySelector(history => history.location.search);
  const hash = useHistorySelector(history => history.location.hash);

  const items = versions.map(version => {
    // The same page in that version, or its main page when the version does not have it.
    const doc = alternateDocVersions[version.name] ?? version.docs.find(d => d.id === version.mainDocId);
    return {
      label: version.label,
      to: activePlugin ? `${doc!.path}${search}${hash}` : '#',
      isActive: () => version.name === displayed!.name,
      onClick: (event: MouseEvent) => {
        if (!activePlugin) event.preventDefault();
        savePreferredVersionName(version.name);
      },
    };
  });

  return (
    <DropdownNavbarItem
      {...props}
      label={props.mobile ? 'Versions' : displayed!.label}
      items={items}
    />
  );
}
