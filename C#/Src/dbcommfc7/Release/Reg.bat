@echo off 
@echo 注册/注销 DBCommOcx.ocx 输入R/r表示注册，输入U/u表示注销
:Reg
set strOcx="DBCommOcx.ocx"  REM 注册ocx控件名称
set strError="ok"
set /P str=请输入： 
if "%str%" == "R" ( regsvr32  "%strOcx%" ) ^
else if "%str%" == "r" ( regsvr32 "%strOcx%" ) ^
else if "%str%" == "U"  ( regsvr32 /u "%strOcx%" ) ^
else if "%str%" == "u" ( regsvr32 /u "%strOcx%" ) ^
else ( set strError="Error" echo 输入有误。)
if "%strError%" == "ok" (echo 如果注册失败，请检查是否是管理员权限运行。) 
echo 如果继续输入“Y/y”其他键退出。
set /P str1= 是否继续?("y/n")
if "%str1%" == "y" goto Reg ^
else if "%str1%" == "y" goto Reg