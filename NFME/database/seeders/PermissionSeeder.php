<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Spatie\Permission\Models\Permission;
use Spatie\Permission\Models\Role;
use Spatie\Permission\PermissionRegistrar;
use App\Models\User;

class PermissionSeeder extends Seeder
{
    public function run()
    {
        // Clear cached permissions
        app()[PermissionRegistrar::class]->forgetCachedPermissions();

        // Create permissions
        $permissions = [
            'create users', 'view users', 'edit users', 'delete users',
            'promote students',
            'create notices', 'view notices', 'edit notices', 'delete notices',
            'create events', 'view events', 'edit events', 'delete events',
            'create syllabi', 'view syllabi', 'edit syllabi', 'delete syllabi',
            'create routines', 'view routines', 'edit routines', 'delete routines',
            'create exams', 'view exams', 'delete exams',
            'create exams rule', 'view exams rule', 'edit exams rule', 'delete exams rule',
            'view exams history',
            'create grading systems', 'view grading systems', 'edit grading systems', 'delete grading systems',
            'create grading systems rule', 'view grading systems rule', 'edit grading systems rule', 'delete grading systems rule',
            'take attendances', 'view attendances', 'update attendances type',
            'submit assignments', 'create assignments', 'view assignments',
            'save marks', 'view marks',
            'create school sessions',
            'create semesters', 'view semesters', 'edit semesters',
            'assign teachers',
            'create courses', 'view courses', 'edit courses',
            'view academic settings', 'update marks submission window', 'update browse by session',
            'create classes', 'view classes', 'edit classes',
            'create sections', 'view sections', 'edit sections'
        ];

        foreach ($permissions as $permission) {
            Permission::firstOrCreate(['name' => $permission, 'guard_name' => 'web']);
        }

        //  Create roles
        $adminRole = Role::firstOrCreate(['name' => 'Admin', 'guard_name' => 'web']);
        $staffRole = Role::firstOrCreate(['name' => 'Staff', 'guard_name' => 'web']);
        $headOffice =Role::firstOrCreate(['name' => 'HeadOffice', 'guard_name' => 'web']);
        $townshipUserRole =Role::firstOrCreate(['name' => 'TownshipUserRole', 'guard_name' => 'web']);

        //  Assign permissions to roles
        $adminRole->givePermissionTo(Permission::all());
        $staffRole->givePermissionTo(Permission::all()); 
        $headOffice->givePermissionTo(Permission::all()); 
        $townshipUserRole->givePermissionTo(Permission::all()); 
        //  Assign roles to existing users
        User::where('role', 'Admin')->get()->each->assignRole('Admin');
        User::where('role', 'Staff')->get()->each->assignRole('Staff');
        User::where('role', 'HeadOffice')->get()->each->assignRole('HeadOffice');
        User::where('role', 'TownshipUserRole')->get()->each->assignRole('TownshipUserRole');

        $this->command->info('Permissions, roles, and user role assignments completed!');
    }
}