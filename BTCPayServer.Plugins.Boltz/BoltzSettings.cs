#nullable enable
using System;
using System.ComponentModel.DataAnnotations;

namespace BTCPayServer.Plugins.Boltz;

public class BoltzServerSettings
{
    [Display(Name = "Allow Plugin for non-admin users")]
    public bool AllowTenants { get; set; }

    [Display(Name = "Log Level")]
    public string LogLevel { get; set; } = "info";

    [Display(Name = "Liquid Esplora Concurrency")]
    [Range(1, 256)]
    public uint? LiquidEsploraConcurrency { get; set; }

    [Display(Name = "Liquid Wallet Sync Interval")]
    [Range(60, 3600)]
    public uint? LiquidWalletSyncInterval { get; set; }
}

public class BoltzSettings
{
    [Display(Name = "GRPC Url", Description = "Test")]
    public Uri? GrpcUrl { get; set; }

    [Display(Name = "Macaroon")] public string? Macaroon { get; set; }

    [Display(Name = "Certificate File Path")] public string? CertFilePath { get; set; }

    public ulong TenantId { get; set; }

    public class Wallet
    {
        public ulong Id { get; set; }
        public string Name { get; set; }
        public bool Readonly { get; set; }
    }

    public Wallet? StandaloneWallet { get; set; }

    public string? GetLightningConnectionString()
        => StandaloneWallet is null
            ? null
            : $"type=boltz;server={GrpcUrl};macaroon={Macaroon};walletId={StandaloneWallet.Id};allowinsecure=true";

    public bool CredentialsPopulated()
    {
        return
            !string.IsNullOrWhiteSpace(GrpcUrl?.ToString()) &&
            !string.IsNullOrWhiteSpace(Macaroon);
    }

    public void SetStandaloneWallet(Boltzrpc.Wallet wallet)
    {
        StandaloneWallet = new BoltzSettings.Wallet { Id = wallet.Id, Name = wallet.Name, Readonly = wallet.Readonly };
    }
}
