<?php

namespace Database\Seeders;

use App\Models\User;
// use Illuminate\Database\Console\Seeds\WithoutModelEvents;
use Illuminate\Database\Seeder;

class DatabaseSeeder extends Seeder
{
    /**
     * Seed the application's database.
     */
    public function run(): void
    {
  $this->call([PermissionSeeder::class,]);
        User::factory()->create([
            'first_name' => 'MG',
            'last_name' => 'MG',
            'username' => 'admin',
            'password' => bcrypt('@dm!n$ms'),
            'gender' => 'female',
            'nationality' => 'Canadian',
            'phone' => '1234567890',
            'address' => '123 Maple St',
            'address2' => 'Apt 1',
            'city' => 'Toronto',
            'zip' => 'M1A1A1',
            'photo' => 'alice.jpg',
            'birthday' => '1990-01-01',
            'religion' => 'Christianity',
            'blood_type' => 'A+',
            'role' => 'Admin',
            'email_verified_at' => now()       
        ]);
        User::factory()->create([
            'first_name' => 'MG',
            'last_name' => 'MG',
            'username' => 'sysadmin',
            'password' => bcrypt('@dm!n$ms'),
            'gender' => 'female',
            'nationality' => 'Canadian',
            'phone' => '1234567890',
            'address' => '123 Maple St',
            'address2' => 'Apt 1',
            'city' => 'Toronto',
            'zip' => 'M1A1A1',
            'photo' => 'alice.jpg',
            'birthday' => '1997-01-01',
            'religion' => 'Christianity',
            'blood_type' => 'A+',
            'role' => 'SysAdmin',
            'email_verified_at' => now()
        ]);
    }
}
