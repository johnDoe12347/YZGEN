<?php

namespace App\Providers;

use Illuminate\Support\ServiceProvider;
use App\Interfaces\CityInterface;
use App\Repositories\CityRepository;
use App\Interfaces\TownshipInterface;
use App\Repositories\TownshipRepository;
use App\Interfaces\SchoolFeesPaymentInterface;
use App\Repositories\SchoolFeesPaymentRepository;
use App\Interfaces\TeacherFeesPaymentInterface;
use App\Repositories\TeacherFeesPaymentRepository;
use App\Interfaces\SchoolInfoInterface;
use App\Repositories\SchoolInfoRepository;
use Illuminate\Pagination\Paginator;
use App\Interfaces\RegionStateInterface;
use App\Repositories\RegionStateRepository;
use App\Repositories\DistinctRepository;
use App\Interfaces\DistinctInterface;
use App\Interfaces\StudentsInterface;
use App\Repositories\StudentsRepository;
use App\Interfaces\ReportInterface;
use App\Repositories\ReportRepository;
use App\Interfaces\UserInterface;
use App\Repositories\UserRepository;
use Illuminate\Support\Facades\Blade;
use App\Helper\PermissionHelper;

class AppServiceProvider extends ServiceProvider
{
    /**
     * Register any application services.
     */
    public function register(): void
    {
        $this->app->bind(CityInterface::class, CityRepository::class);
        $this->app->bind(TownshipInterface::class, TownshipRepository::class);
        $this->app->bind(RegionStateInterface::class, RegionStateRepository::class);
        $this->app->bind(DistinctInterface::class, DistinctRepository::class);
        // Bind interfaces to implementations
        $this->app->bind(
            \App\Interfaces\RoomAssetInterface::class,
            \App\Repositories\RoomAssetRepository::class
        );
        $this->app->bind(\App\Interfaces\SchoolAssetInterface::class, \App\Repositories\SchoolAssetRepository::class);
        $this->app->bind(SchoolFeesPaymentInterface::class, SchoolFeesPaymentRepository::class);
        $this->app->bind(TeacherFeesPaymentInterface::class, TeacherFeesPaymentRepository::class);
        $this->app->bind(SchoolInfoInterface::class, SchoolInfoRepository::class);
        $this->app->bind(StudentsInterface::class, StudentsRepository::class);
        $this->app->bind(ReportInterface::class, ReportRepository::class);
        $this->app->bind(UserInterface::class, UserRepository::class);
    }

    /**
     * Bootstrap any application services.
     */
    public function boot(): void
    {
        Paginator::useBootstrap();
        Blade::if('canWrite', function ($route = null) {
            return PermissionHelper::canWrite($route);
        });

        Blade::if('canRead', function ($route = null) {
            return PermissionHelper::canRead($route);
        });
    }
}
