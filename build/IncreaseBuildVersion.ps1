#Read CSPROJ XML
$slnRoot = Split-Path -Path $PSScriptRoot -Parent
$csprojXMLPath = "$slnRoot\TransactionMonitorMP\TransactionMonitorMP.csproj"
$csprojXML = New-Object xml
$csprojXML.Load($csprojXMLPath)

#Get build version
$version = $csprojXML.SelectSingleNode("//Project/PropertyGroup/Version")
$versionCS = [Version]::new($version.InnerText)

#Increment build version
$major = $versionCS.Major
$minor = $versionCS.Minor
$build = $versionCS.Build
$newRevision = $versionCS.Revision + 1

$newVersion = [Version]::new($major, $minor, $build, $newRevision)

#Set new version to CSPROJ
$version.InnerText = $newVersion.ToString()
$csprojXML.Save($csprojXMLPath)