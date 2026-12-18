@echo off
rem HC Zoho Cash Advance puller - every 15 min. Appends one summary line to log.
cd /d "C:\Users\User\Downloads\Sunny&Payroll Sys\hc-payroll\tools"
echo %date% %time% >> "C:\Users\User\Downloads\Sunny&Payroll Sys\hc-payroll\tools\zoho_pull.log"
"C:\Users\User\Desktop\HR Master Automation\.venv\Scripts\python.exe" zoho_pull.py --write >> "C:\Users\User\Downloads\Sunny&Payroll Sys\hc-payroll\tools\zoho_pull.log" 2>&1
