<?php

namespace App\Http\Middleware;

use Closure;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use App\Models\SchoolSession;

class CheckTeacherTypeMiddleware
{
    public function handle(Request $request, Closure $next, $type)
    {
        $user = Auth::user();

        if (!$user || $user->role !== 'Teacher') {
            abort(403, 'Unauthorized');
        }
        // Ensure session exists
        $sessionId = session('current_school_session_id');
        if (!$sessionId) {
            $activeSession = SchoolSession::orderByDesc('id')->first();
            if (!$activeSession) {
                abort(403, 'No active school session');
            }
            session(['current_school_session_id' => $activeSession->id]);
            $sessionId = $activeSession->id;
        }
        $isClassOwner = app('App\Interfaces\AssignedTeacherInterface')
            ->checkClassOwnerTeacher($sessionId, $user->id);
        //  Route-specific logic
        if ($type === 'class-owner' && !$isClassOwner) {
            abort(403, 'This page is for class owner teachers only');
        }
        if ($type === 'subject-teacher' && $isClassOwner) {
            // ALLOW subject teachers even if they are class owners elsewhere
            return $next($request);
        }
        return $next($request);
    }
}
