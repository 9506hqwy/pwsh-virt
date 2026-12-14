# PowerShell Libvirt Module

This module provides to communicate Libvirt server for PowerShell v5.1 or later.

## Installation

1. Download module archive from [release page](https://github.com/9506hqwy/pwsh-virt/releases).

   |        File        |  PSVersion   |        Transport        |
   | :----------------: | :----------: | :---------------------: |
   | PwshVirt_en-US.msi |     5.1      |        TCP / TLS        |
   | PwshVirt_ja-JP.msi |     5.1      |        TCP / TLS        |
   | PwshVirt-Desk.zip  |     5.1      |        TCP / TLS        |
   | PwshVirt-Core.zip  | 7.6 or later | TCP / TLS / Unix Domain |

2. If need, remove Zone.Identifier from archive.

   ```powershell
   Unblock-File PwshVirt-Desk.zip
   ```

3. Extract archive to [PSModulePath](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.core/about/about_psmodulepath).
   The module's folder name is 'PwshVirt'.

## Server Configuration

This module connects to Libvirt server with TCP or TLS or Unix domain socket.

Now, authentication method `SASL` does not be implemented.

Configure Libvirt server in */etc/libvirt/libvirtd.conf*

* TCP

  ```text
  listen_tcp = 1
  auth_tcp=none
  ```

* TLS

  ```text
  listen_tls = 1
  ```

## Usage

```powershell
Import-Module PwshVirt

# connect to Libvirt server using tcp protocol.
Connect-VirtServer -Transport tcp

# list all defined domain.
Get-VirtDomain

# disconnect from Libvirt server.
Disconnect-VirtServer
```

## Help

see [docs](./docs) directory.

## TODO

* Contains markdown format at examples in help file. (see [GetExamples](https://github.com/PowerShell/platyPS/blob/v1.0.0/src/MarkdownReader/CommandHelpMarkdownReader.cs#L1104))
