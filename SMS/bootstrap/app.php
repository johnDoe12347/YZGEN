<?php

use Illuminate\Foundation\Application;
use Illuminate\Foundation\Configuration\Exceptions;
use Illuminate\Foundation\Configuration\Middleware;
use App\Http\Middleware\RoleMiddleware;

return Application::configure(basePath: dirname(__DIR__))
    ->withRouting(
        web: __DIR__ . '/../routes/web.php',
        commands: __DIR__ . '/../routes/console.php',
        health: '/up',
    )
    ->withMiddleware(function (Middleware $middleware) {
        $middleware->web(append: [
            \App\Http\Middleware\LocalizationMiddleware::class,
        ]);
    })
    ->withMiddleware(function ($middleware) {
        $middleware->alias([
            'role' => RoleMiddleware::class,
            'localization' => \App\Http\Middleware\LocalizationMiddleware::class,
            'teacher.type' => \App\Http\Middleware\CheckTeacherTypeMiddleware::class,
        ]);
    })
    ->withExceptions(function (Exceptions $exceptions) {})->withProviders([
        App\Providers\ViewServiceProvider::class,
    ])
    ->create();
