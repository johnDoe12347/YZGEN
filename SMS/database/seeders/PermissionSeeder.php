<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\Hash;
use Spatie\Permission\Models\Permission;
use Spatie\Permission\Models\Role;
use Spatie\Permission\PermissionRegistrar;

class PermissionSeeder extends Seeder
{
    public function run()
    {
        // Reset cached roles and permissions
        app()[PermissionRegistrar::class]->forgetCachedPermissions();

        // use configured guard name to avoid GuardDoesNotMatch errors
        $guard = config('auth.defaults.guard');

        // create permissions (idempotent)
        $permissions = [
                'create roles','view roles','edit roles','delete roles',
                'create users','view users','edit users','delete users',
                'promote students',
                'create notices','view notices','edit notices','delete notices',
                'create events','view events','edit events','delete events',
                'create syllabi','view syllabi','edit syllabi','delete syllabi',
                'create routines','view routines','edit routines','delete routines',
                'create exams','view exams','delete exams',
                'create exams rule','view exams rule','edit exams rule','delete exams rule','view exams history',
                'create grading systems','view grading systems','edit grading systems','delete grading systems',
                'create grading systems rule','view grading systems rule','edit grading systems rule','delete grading systems rule',
                'take attendances','view attendances','update attendances type',
                'submit assignments','create assignments','view assignments',
                'save marks','view marks',
                'create school sessions',
                'create semesters','view semesters','edit semesters','assign teachers',
                'create courses','view courses','edit courses',
                'view academic settings','update marks submission window','update browse by session',
                'create classes','view classes','edit classes',
                'create sections','view sections','edit sections'
            ];

            foreach ($permissions as $perm) {
                Permission::updateOrCreate([
                    'name' => $perm,
                ],[
                    'guard_name' => $guard,
                ]);
            }

        // create default roles and assign permissions
        $adminRole = Role::updateOrCreate([
            'name' => 'Admin',
        ],[
            'guard_name' => $guard,
        ]);
        $sysAdminRole = Role::updateOrCreate([
            'name' => 'SysAdmin',
        ],[
            'guard_name' => $guard,
        ]);

        // Give roles appropriate permissions (both get all for now)
        $allPermissions = Permission::where('guard_name', $guard)->get();
        $sysAdminRole->syncPermissions($allPermissions);
        $adminRole->syncPermissions($allPermissions);

        // create admin user idempotently and assign role
        $user = \App\Models\User::firstOrCreate(
            ['username' => 'admin'],
            [
                'first_name' => 'MG',
                'last_name' => 'MG',
                'password' => Hash::make(env('SEED_ADMIN_PASSWORD', '@dm!n$ms')),
                'gender' => 'male',
                'nationality' => 'Bangladeshi',
                'phone' => '01771519627',
                'address' => 'ptk',
                'city' => 'ptk',
                'zip' => '8640',
                'role' => 'Admin'
            ]
        );
        // assign spatie role to seeded user
        $user->assignRole($adminRole);

        $user_system_admin = \App\Models\User::firstOrCreate(
            ['username' => 'sysadmin'],
            [
                'first_name' => 'MG',
                'last_name' => 'SYSTEM ADMIN',
                'password' => Hash::make(env('SEED_ADMIN_PASSWORD', '@dm!n$ms')),
                'gender'=>'male',
                'nationality'=>'MYANMAR',
                'phone'=>'01771519627',
                'address'=>'ptk',
                'city'=>'ptk',
                'zip'=>'8640',
                'role'=>'SysAdmin'
            ]
        );
        // assign spatie role to seeded user
        $user_system_admin->assignRole($sysAdminRole);
    }
}
