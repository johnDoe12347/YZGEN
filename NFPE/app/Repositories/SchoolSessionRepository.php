<?php

namespace App\Repositories;

use App\Models\SchoolSession;
use App\Interfaces\SchoolSessionInterface;

class SchoolSessionRepository implements SchoolSessionInterface
{
    public function getLatestSession()
    {
        $school_session = SchoolSession::latest()->first();
        if ($school_session) {
            return $school_session;
        } else {
            return (object) ['id' => 0];
        }
    }

    public function getAll()
    {
        return SchoolSession::get();
    }

    // public function getPreviousSession()
    // {
    //     $lastTwoSessions = SchoolSession::orderBy('id', 'desc')
    //         ->take(2)
    //         ->get()
    //         ->toArray();
    //     return (count($lastTwoSessions) < 2) ? [] : $lastTwoSessions[1];
    // }
    public function getPreviousSession()
    {
        $lastTwoSessions = SchoolSession::orderBy('id', 'desc')
            ->take(2)
            ->get();

        return ($lastTwoSessions->count() < 2) ? null : $lastTwoSessions[1];
    }

    public function create($request)
    {
        try {
            SchoolSession::create([
                'session_name' => $request['session_name'] // 2026-2027
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to create School Session. ' . $e->getMessage());
        }
    }

    public function browse($request)
    {
        try {
            $session = $this->getSessionById($request['session_id']);
            SchoolSession::withoutTimestamps(function () {
                SchoolSession::query()->update(['is_current_year' => 0]);
            });
            $session->update(['is_current_year' => 1, 'updated_at' => now()]);
            if (!$session) {
                throw new \Exception('Selected session not found.');
            }
            session(['browse_session_id' => $session->id]);
            session(['browse_session_name' => $session->session_name]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to set School Session for browsing. ' . $e->getMessage());
        }
    }

    public function getSessionById($id)
    {
        return SchoolSession::find($id);
    }
}
