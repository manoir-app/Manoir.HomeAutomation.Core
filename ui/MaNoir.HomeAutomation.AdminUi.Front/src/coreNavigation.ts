import { useEffect, useState } from 'react';
import { getPublicBasePath } from './runtimeConfig';

export interface CoreNavigationDomain {
  id: string;
  label: string;
  icon: string;
  href?: string | null;
}

const settingsDomainIds = ['settings', 'platform'];
const fallbackSettingsHref = '/platform';

// The Core API is served on the same host, under /api/core, whatever the module prefix is.
const coreApiBaseUrl = (import.meta.env.VITE_CORE_API_BASE_URL ?? '/api/core').replace(/\/$/, '');

export function isSettingsDomain(domain: CoreNavigationDomain) {
  return settingsDomainIds.includes(domain.id);
}

/**
 * Loads the application domains from the Core, so a module shows the same header as the Platform.
 * Fails silently: the module stays usable without the domain bar when the Core is unreachable
 * or the user session is not valid.
 */
export function useCoreDomains(): CoreNavigationDomain[] {
  const [domains, setDomains] = useState<CoreNavigationDomain[]>([]);

  useEffect(() => {
    const controller = new AbortController();

    fetch(`${coreApiBaseUrl}/system/admin-navigation`, {
      credentials: 'include',
      headers: { Accept: 'application/json' },
      signal: controller.signal,
    })
      .then((response) => (response.ok ? response.json() : Promise.reject(new Error(`Core ${response.status}`))))
      .then((payload: { domains?: CoreNavigationDomain[] }) => setDomains(payload.domains ?? []))
      .catch(() => undefined);

    return () => controller.abort();
  }, []);

  return domains;
}

/** Domain of the current module: the one whose link lives under the module prefix. */
export function findActiveDomainId(domains: CoreNavigationDomain[]) {
  const prefix = getPublicBasePath();
  if (!prefix) {
    return undefined;
  }

  return domains.find((domain) => domain.href && (domain.href === prefix || domain.href.startsWith(`${prefix}/`)))?.id;
}

export function getSettingsHref(domains: CoreNavigationDomain[]) {
  return domains.find(isSettingsDomain)?.href ?? fallbackSettingsHref;
}
