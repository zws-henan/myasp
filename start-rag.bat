@echo off
chcp 65001 >nul
title Start RAG Service
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0start-rag.ps1" %*
echo.
pause
