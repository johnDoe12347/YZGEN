<?php

namespace App\Traits;

use App\Models\SchoolSession as ModelSchoolSession;

trait SchoolSession
{
    /**
     * @param string $request
     *
     * @return string
     */
    // public function getSchoolCurrentSession() {
    //     $current_school_session_id = 0;

    //     if (session()->has('browse_session_id')){
    //         $current_school_session_id = session('browse_session_id');
    //     } else {
    //         $latest_school_session = $this->schoolSessionRepository->getLatestSession();

    //         if($latest_school_session){
    //             $current_school_session_id = $latest_school_session->id;
    //         }
    //     }

    //     return $current_school_session_id;
    // }
    public function getSchoolCurrentSession()
    {
        $current_school_session_id = 0;

        if (session()->has('browse_session_id')) {
            $sessionId = session('browse_session_id');
            $exists = ModelSchoolSession::where('id', $sessionId)->exists();
            if ($exists) {
                $current_school_session_id = $sessionId;
            } else {
                session()->forget('browse_session_id'); // remove invalid session
            }
        }

        if ($current_school_session_id === 0) {
            $latest_school_session = ModelSchoolSession::where('is_current_year', 1)->first();
            if ($latest_school_session) {
                $current_school_session_id = $latest_school_session->id;
            }
        }

        return $current_school_session_id;
    }
}
