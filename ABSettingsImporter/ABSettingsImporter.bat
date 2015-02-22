@echo off

rem load config
call ABSettingsImporter.config.bat

rem run backup
ABSettingsImporter.exe -i="%dbhostname%" -d="%dbname%" -u="%dbusername%" -p="%dbpassword%" -s="%syncremote%" -a="%adddefaultvalues%" -f="%filename%"

exit
