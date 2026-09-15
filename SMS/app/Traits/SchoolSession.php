<?php

namespace App\Traits;

use App\Models\SchoolSession as SchoolSessionModel;

trait SchoolSession
{
    public function getSchoolCurrentSession(): int
    {
        if (!app()->runningInConsole() && session()->has('browse_session_id')) {
            return (int) session('browse_session_id');
        }
        if (property_exists($this, 'schoolSessionRepository')
            && $this->schoolSessionRepository) {

            $latest = $this->schoolSessionRepository->getLatestSession();
            return $latest?->id ?? 0;
        }
        $latest = SchoolSessionModel::orderByDesc('id')->first();

        return $latest?->id ?? 0;
    }
}
