# FinCoTrack Frontend

This folder contains the web interface for FinCoTrack. It is built with Vue 3
and Vite.

## Requirements

- Node.js `20.19` or later in the `20.x` line, or `22.12` or later.
- npm, which is included with Node.js.

You can check that both are installed by running:

```sh
node --version
npm --version
```

## Start the development server

Run these commands from the root of the repository:

```sh
cd frontend/finCoTrack-Frontend
npm ci
npm run dev
```

`npm ci` installs the exact dependency versions recorded in `package-lock.json`.
You only need to run it again if the dependencies change or you remove
`node_modules`.

When Vite starts, open the local address printed in the terminal. By default,
it is <http://localhost:5173>. Keep the terminal running while you use the
site; stop the server with `Ctrl+C`.

Vite reloads the page when you change frontend files. If port `5173` is already
in use, Vite may print a different address; use the address it shows.

## Backend connection

The frontend forwards requests beginning with `/api` to
`https://localhost:7219`. To use features that call the API, start the FinCoTrack
backend at that address before using them. If your backend uses a different
address, update the proxy target in `vite.config.ts`.

## Create and preview a production build

To check and build the frontend, run:

```sh
npm run build
```

To serve that build locally for a quick preview, run:

```sh
npm run preview
```

The preview address is printed in the terminal. The preview command serves the
already-built files; run `npm run build` again after making changes.
