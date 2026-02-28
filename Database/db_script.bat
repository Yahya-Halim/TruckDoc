echo off

rem batch file to run a sql script with sqlexpress

sqlcmd -S localhost -E -i TruckDB.sql
rem sqlcmd -S 127.0.0.1 -E -i %1

echo .
echo if no error messages appear, the db was created
echo but you should still check for yourself
pause

