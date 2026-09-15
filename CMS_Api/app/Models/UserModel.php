<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Notifications\Notifiable;
use Illuminate\Support\Facades\Hash;
use Illuminate\Foundation\Auth\User as Authenticatable;
use Laravel\Sanctum\HasApiTokens;
use App\Traits\Auditable;

class UserModel extends Authenticatable
{
    use Auditable;
    protected $table = 'users';
    /** @use HasFactory<\Database\Factories\SchoolUserFactory> */
    use HasApiTokens, HasFactory, Notifiable;

    protected $fillable = [
        'name',
        'department_id',
        'email',
        'password',
        'is_delete',
        'profile_path',
        'is_remember_me',
        'signin_attempts',
        'is_system_user'
    ];

    protected $hidden = [
        'created_at',
        'updated_at',
        'deleted_at',
        'is_locked',
    ];

    protected $casts = [
        'expired_at' => 'datetime',
    ];

    public function userrole()
    {
        return $this->hasOne(UserRoleModel::class, 'user_id', 'id');
    }

    public function role()
    {
        return $this->hasOneThrough(
            RoleModel::class,     // The final destination (the name of the role)
            UserRoleModel::class, // The intermediate table
            'user_id',            // FK on user_roles
            'id',                 // FK on roles
            'id',                 // Local PK on users
            'role_id'             // FK on user_roles that points to roles
        );
    }

    protected static function booted()
    {
        static::creating(function ($model) {
            // force updated_at to be NULL on create
            $model->updated_at = null;
        });
    }

    /**
     * Automatically hash passwords when they're set.
     */
    public function setPasswordAttribute($value)
    {
        if (empty($value)) {
            $this->attributes['password'] = null;
            return;
        }

        $this->attributes['password'] = Hash::needsRehash($value) ? Hash::make($value) : $value;
    }

    /**
     * Generate and persist an OTP for this school user.
     *
     * @param int $length
     * @param int $minutes
     * @return string
     */
    public function generateOtp(int $length = 6, int $minutes = 10): string
    {
        $min = (int) pow(10, $length - 1);
        $max = (int) pow(10, $length) - 1;
        $otp = (string) rand($min, $max);

        $this->otp = $otp;
        $this->expired_at = now()->addMinutes($minutes);
        $this->save();

        return $otp;
    }

    /**
     * Validate a provided OTP against the stored one and expiry.
     */
    public function isOtpValid(string $otp): bool
    {
        if (empty($this->otp)) {
            return false;
        }

        if ($this->expired_at && $this->expired_at->isPast()) {
            return false;
        }

        return hash_equals((string) $this->otp, (string) $otp);
    }

    /**
     * Invalidate current OTP.
     */
    public function invalidateOtp(): void
    {
        $this->otp = null;
        $this->expired_at = null;
        $this->save();
    }

}
