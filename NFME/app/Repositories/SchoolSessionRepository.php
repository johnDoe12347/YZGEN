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

    public function getPreviousSession()
    {
        $lastTwoSessions = SchoolSession::orderBy('id', 'desc')
            ->take(2)
            ->get();
        // ->toArray();
        return (count($lastTwoSessions) < 2) ? [] : $lastTwoSessions[1];
    }

    public function create($request)
    {
        try {
            SchoolSession::query()->update(['is_current_year' => 0]);
            SchoolSession::create([
                'session_name' => $request['session_name'],
                'is_current_year' => 1,
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to create School Session. ' . $e->getMessage());
        }
    }

    public function browse($request)
    {
        // try {
        //     if (
        //         session()->has('browse_session_id')
        //         && ($request['session_id'] == $this->getLatestSession()->id)
        //     ) {
        //         session()->forget(['browse_session_id', 'browse_session_name']);
        //     } else {
        //         session(['browse_session_id' => $request['session_id']]);
        //         session(['browse_session_name' => $this->getSessionById($request['session_id'])->session_name]);
        //     }
        // } catch (\Exception $e) {
        //     throw new \Exception('Failed to set School Session for browsing. ' . $e->getMessage());
        // }
        try {
            $session = $this->getSessionById($request['session_id']);

            if (!$session) {
                throw new \Exception('Selected session not found.');
            }
            // set all sessions to not current year, then set the selected session as current year
            SchoolSession::query()->update(['is_current_year' => 0]);
            // Update the selected session to be the current year
            SchoolSession::query()->where('id', $session->id)->update(['is_current_year' => 1]);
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
