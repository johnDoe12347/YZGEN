<?php

namespace App\Providers;

use App\Interfaces\AssignedTeacherInterface;
use Illuminate\Support\ServiceProvider;
use App\Interfaces\CityInterface;
use App\Repositories\CityRepository;
use App\Interfaces\TownshipInterface;
use App\Repositories\TownshipRepository;
use App\Interfaces\SchoolFeesPaymentInterface;
use App\Repositories\SchoolFeesPaymentRepository;
use App\Interfaces\TeacherFeesPaymentInterface;
use App\Repositories\TeacherFeesPaymentRepository;
use App\Interfaces\RegionStateInterface;
use App\Repositories\RegionStateRepository;
use App\Interfaces\DistinctInterface;
use App\Interfaces\StudentDataMigrationInterface;
use App\Repositories\DistinctRepository;
use App\Repositories\StudentDataMigrationRepository;
use Illuminate\Pagination\Paginator;
use App\Repositories\RoleRepository;
use App\Interfaces\RoleInterface;
use App\Repositories\AssignedTeacherRepository;
use App\Interfaces\HolidayInterface;
use App\Repositories\HolidayRepository;
use App\Interfaces\GradingRuleInterface;
use App\Repositories\GradingRuleRepository;
use App\Interfaces\RoomAssetInterface;
use App\Repositories\RoomAssetRepository;
use App\Interfaces\SchoolAssetInterface;
use App\Repositories\SchoolAssetRepository;
use App\Interfaces\MessageBoxInterface;
use App\Repositories\MessageBoxRepository;
use App\Interfaces\LeaveRequestInterface;
use App\Repositories\LeaveRequestRepository;
use App\Interfaces\SchoolLocationInterface;
use App\Repositories\SchoolLocationRepository;
use App\Interfaces\ExpenseTypeInterface;
use App\Repositories\ExpenseTypeRepository;
use App\Interfaces\ExpenseInterface;
use App\Repositories\ExpenseRepository;

class AppServiceProvider extends ServiceProvider
{
    /**
     * Register any application services.
     */
    public function register(): void
    {
        $this->app->bind(CityInterface::class, CityRepository::class);
        // Bind interfaces to implementations
        $this->app->bind(RoomAssetInterface::class, RoomAssetRepository::class);
        $this->app->bind(SchoolAssetInterface::class, SchoolAssetRepository::class);
        $this->app->bind(SchoolFeesPaymentInterface::class, SchoolFeesPaymentRepository::class);
        $this->app->bind(TeacherFeesPaymentInterface::class, TeacherFeesPaymentRepository::class);
        $this->app->bind(RegionStateInterface::class, RegionStateRepository::class);
        $this->app->bind(DistinctInterface::class, DistinctRepository::class);
        $this->app->bind(TownshipInterface::class, TownshipRepository::class);
        $this->app->bind(RoleInterface::class, RoleRepository::class);
        $this->app->bind(StudentDataMigrationInterface::class, StudentDataMigrationRepository::class);
        $this->app->bind(AssignedTeacherInterface::class, AssignedTeacherRepository::class);
        $this->app->bind(HolidayInterface::class, HolidayRepository::class);
        $this->app->bind(GradingRuleInterface::class, GradingRuleRepository::class);
        $this->app->bind(MessageBoxInterface::class, MessageBoxRepository::class);
        $this->app->bind(LeaveRequestInterface::class, LeaveRequestRepository::class);
        $this->app->bind(SchoolLocationInterface::class, SchoolLocationRepository::class);
        $this->app->bind(ExpenseTypeInterface::class, ExpenseTypeRepository::class);
        $this->app->bind(ExpenseInterface::class, ExpenseRepository::class);
    }

    /**
     * Bootstrap any application services.
     */
    public function boot(): void
    {
        Paginator::useBootstrap();
    }
}
