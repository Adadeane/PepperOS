# PepperOS

A native UWP shell for the PepperOS web OS. The app is just a full-screen
legacy WebView (WebView2 is not supported on Xbox) pointed at
https://os.evilwizardco.com — all of the OS itself lives
on the web, so new apps and games ship by deploying to the server, with no
new package needed.

Built free in the cloud with GitHub Actions (windows-latest runner, MSBuild).
Each build generates a fresh self-signed test certificate (subject `CN=Pepper`)
and signs the package with it; the matching `.cer` is uploaded alongside the
package so it can be trusted on a dev-mode Xbox before installing.

## Install on a dev-mode Xbox One

1. Install `PepperOS.cer` on the console (trust the certificate).
2. Install the `.msixbundle` via the Device Portal
   (`https://<xbox-ip>:11443/api/app/packagemanager/package`).
3. Launch PepperOS from the dev dashboard.

## Build locally

Visual Studio 2022 with the Universal Windows Platform workload, then
`msbuild PepperOS.sln /p:Configuration=Release /p:Platform=x64`.
