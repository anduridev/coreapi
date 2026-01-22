

IF EXISTS ( SELECT 1FROM sys.columns WHERE Name = 'Remarks' AND Object_ID = OBJECT_ID('Master.Products'))
BEGIN
	ALTER TABLE Master.Products
	ALTER COLUMN Remarks NVARCHAR(4000) NULL;
end

IF not EXISTS ( SELECT 1FROM sys.columns WHERE Name = 'DestinationVaultId' AND Object_ID = OBJECT_ID('Finance.CryptoSweeping'))
BEGIN
	ALTER TABLE Finance.CryptoSweeping
	ADD DestinationVaultId NVARCHAR(100) NULL;
end
 if exists (select * from master.Products WHERE  CurrencyType='Crypto')
 begin
update master.Products set Remarks='<p>       Crypto QR code payments are fast and secure, processed directly between users without intermediaries. All transactions are encrypted and recorded on an immutable blockchain for transparency. Users should monitor cryptocurrency conversion rates due to price fluctuations. </p>' WHERE  CurrencyType='Crypto'
end


if exists (select * from common.TenantConfigurations where Name = 'CompanyConfiguration')
begin
update common.TenantConfigurations set ValueorJson='[{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TLrwaCFPmjwKgTXNdyRCSNLc58NsWazaQG"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"USDT","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST3_MF5D","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDC_AMOY_POLYGON_TEST_7WWV","Address":"0x0Fd9e8d3aF1aaee056EB9e802c3A762a667b1904"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"USDT","NetWork":"POLYGON","NetworkId":"LINK_AMOY_POLYGON_TEST_37NI","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426"},{"AddressType":"GasStation","VaultId":"6802","Amount":"30","Coin":"TRX","NetWork":"TRC-20","NetworkId":"TRX_TEST","Address":"TP2RgQcpkL84JGDv8Y7qhg6wbHsAxkzF47"},{"AddressType":"ProfitWallet","VaultId":"7291","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TL6sJvv5U9DxHViVS18Vs3P1eDiDqNk86B"},{"AddressType":"GasStation","VaultId":"6802","Amount":"2","Coin":"POL","NetWork":"POLYGON","NetworkId":"AMOY_POLYGON_TEST","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"BTC","NetWork":"BTC","NetworkId":"BTC_TEST","Address":"tb1qmny9550p8ljg957nw3tx2ttrjs0pzg33jvd2l8"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"ETH","NetWork":"ERC-20","NetworkId":"BASECHAIN_ETH_TEST5","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TTzFrqg6so2rZUZZpFwR5krMVA9pbmtYSQ"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDT","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST5_X1XS","Address":"0xC5A510E8DB1DcEB65A86dFfAC55cfbb3Ba64acE9"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"BTC","NetWork":"BTC","NetworkId":"BTC_TEST","Address":"tb1q5f436xz428m8ztugv4nptf779uju4tz6tj2d87"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDC_AMOY_POLYGON_TEST_7WWV","Address":"0xC5A510E8DB1DcEB65A86dFfAC55cfbb3Ba64acE9"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"ETH","NetWork":"ERC-20","NetworkId":"BASECHAIN_ETH_TEST5","Address":"0xC5A510E8DB1DcEB65A86dFfAC55cfbb3Ba64acE9"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"MYRC","NetWork":"Arbitrum","NetworkId":"ETH-AETH_RIN","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"MYRC","NetWork":"Arbitrum","NetworkId":"ARBITRUM_SEPOLIA","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"XSGD","NetWork":"Arbitrum","NetworkId":"ARBITRUM_SEPOLIA","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"XSGD","NetWork":"Arbitrum","NetworkId":"ETH-AETH_SEPOLIA","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"GasStation","VaultId":"6802","Amount":"30","Coin":"MYRC","NetWork":"Arbitrum","NetworkId":"ETH-AETH_RIN","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"GasStation","VaultId":"6802","Amount":"30","Coin":"XSGD","NetWork":"Arbitrum","NetworkId":"ETH-AETH_SEPOLIA","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"FiatRepublicMasterAccount","VaultId":"","Amount":"","Coin":"USD","NetWork":"","NetworkId":"","Address":"fac_xpn6le15j4pe0v9jo4"},{"AddressType":"WithdrawVault","VaultId":"8941","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TQZU9VXp8dbaUJjHk8iWgVGRddk2ci6VeC"},{"AddressType":"WithdrawVault","VaultId":"8941","Coin":"USDT","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST3_MF5D","Address":"0xA00c8Be27c9B075a5aD6Dc28cDcAAB61D34149ad"}]' where Name = 'CompanyConfiguration'
end


if exists (select * from common.Template where ScreenName='DepositFiat')
begin
update Common.Template set TemplateContent='<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width,initial-scale=1">
  <title>Document</title>
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;1,100;1,200;1,300;1,400;1,500;1,600;1,700&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet">
  <style type="text/css">body,p,td{font-family:"IBM Plex Sans",sans-serif;font-optical-sizing:auto}</style>
</head>
<body>
  <table style="border-style:none;font-family:IBM Plex Sans,sans-serif;margin:auto;height:100%;width:600px;background-color:#c3c4c60a;padding:30px 40px" cellpadding="0" cellspacing="0">
    <tbody>
      <tr>
        <td style="color:#000;font-size:20px;font-weight:600;padding-bottom:14px">
          <img src="https://rapidzstoragespacetst.blob.core.windows.net/images/rapidz-dark.svg" alt="Rapidz Logo" style="max-width:200px;height:auto">
        </td>
      </tr>
      <tr>
        <td>
          <table style="padding-top:28px">
            <tbody>
              <tr>
                <td style="color:#000;font-size:20px;font-weight:600;padding-bottom:14px">Dear {{CustomerName}}</td>
              </tr>
              <tr>
                <td style="color:#555e67;font-size:16px;font-weight:400">
                  {{#if IsSubmitted}} Your request for a fiat deposit has been submitted successfully. {{/if}}
                  {{#if IsApproved}} Your request for a fiat deposit has been approved and has been credited to your account. {{/if}}
                  {{#if IsPending}}Your request for a fiat deposit is currently being processed. {{/if}}
                  {{#if IsRejected}}We regret to inform you that your request for a fiat deposit has been rejected.{{/if}}
                </td>
              </tr>
              <tr>
                <td style="padding-top:26px">
                  <table style="border-radius:5px;border:1px solid #e5ecf2;background:#f4f7fa;height:100%;width:100%;padding:12px">
                    <tbody>
                      <tr>
                        <td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Coin:</p></td>
                        <td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Coin}}</p></td>
                      </tr>
                      <tr>
                        <td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">DepositedAmount:</p></td>
                        <td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{DepositedAmount}}</p></td>
                      </tr>
                      <tr>
                        <td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Fee:</p></td>
                        <td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Fee}}</p></td>
                      </tr>
                      <tr>
                        <td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">ReceivedAmount:</p></td>
                        <td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{ReceivedAmount}}</p></td>
                      </tr>
                      <tr>
                        <td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Date & Time:</p></td>
                        <td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Date}}</p></td>
                      </tr>
                      <tr>
                        <td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Sender Name:</p></td>
                        <td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Sender}}</p></td>
                      </tr>
                      <tr>
                        <td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">IBAN/Account No:</p></td>
                        <td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Address}}</p></td>
                      </tr>
                    </tbody>
                  </table>
                </td>
              </tr>
            </tbody>
          </table>
        </td>
      </tr>
    </tbody>
  </table>
</body>
</html>
' where ScreenName='DepositFiat'
end
