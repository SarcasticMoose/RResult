# RResults docs

The documentation site for RResults, built with [Docusaurus](https://docusaurus.io/) and published at <https://sarcasticmoose.github.io/RResults/>.

## Develop

```bash
bun install
bun run start      # dev server with live reload at http://localhost:3000/RResults/
```

## Build

```bash
bun run typecheck
bun run build      # static site in build/
bun run serve      # serve build/ locally
```

The build reads the package list from the `.csproj` files in `../src` and the latest version from NuGet, so run it from a full checkout.

## Deploy

The release pipeline ([`publish.yml`](../.github/workflows/publish.yml)) runs on every push to `master` and deploys the docs to GitHub Pages through [`docs.yml`](../.github/workflows/docs.yml). When the push makes a release, the site is built from the new tag after the packages are on NuGet; otherwise it is built from `master`. Docs commits never make a release on their own. Pull requests that touch `docs/` only build the site.

To redeploy by hand, run the **Docs** workflow (Actions → Docs → Run workflow).

The repository's Pages source must be set to **GitHub Actions** (Settings → Pages → Build and deployment).
