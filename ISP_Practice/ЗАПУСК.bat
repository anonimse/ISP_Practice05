@echo off
chcp 65001 >nul
title ИС Интернет-провайдер - Запуск

echo.
echo ═══════════════════════════════════════════════════════════
echo   ИС "Интернет-провайдер"
echo   Учебная практика ПМ.05
echo ═══════════════════════════════════════════════════════════
echo.
echo 🚀 Запуск приложения...
echo.

cd /d "%~dp0PracticeApp"
dotnet run

if errorlevel 1 (
    echo.
    echo ❌ Ошибка запуска!
    echo.
    echo Возможные причины:
    echo - Не установлен .NET SDK 10.0
    echo - Ошибка компиляции проекта
    echo.
    echo Попробуйте:
    echo 1. Проверить версию: dotnet --version
    echo 2. Пересобрать проект: dotnet build
    echo.
    pause
) else (
    echo.
    echo ✅ Приложение закрыто
    echo.
)
