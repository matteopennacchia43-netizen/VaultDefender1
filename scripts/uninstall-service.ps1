$serviceName = "VaultDefenderService"
sc.exe stop $serviceName
sc.exe delete $serviceName
