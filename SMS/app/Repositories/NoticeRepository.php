<?php

namespace App\Repositories;

use App\Models\Notice;
use Carbon\Carbon;

class NoticeRepository
{
    public function store($request)
    {
        try {
            Notice::create([
                'notice'        => $request['notice'],
                'session_id'    => $request['session_id'],
                'from_date'     => $request['from_date'],
                'to_date'       => $request['to_date'],
                'notice_type'   => $request['notice_type'],
                'class_id'      => $request['class_id'],
                'notice_title'      => $request['notice_title'],
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to save Notice. ' . $e->getMessage());
        }
    }

    public function getAll($session_id)
    {
        return Notice::where('session_id', $session_id)
            ->orderBy('id', 'desc')
            ->paginate(5);
    }

    public function getActiveNotices($session_id)
    {
        $today = Carbon::today()->toDateString();

        $noticesforadmin = Notice::where('session_id', $session_id)
                    ->where('to_date', '>=', $today)
                    ->with(['schoolClass']);
                    
        return $noticesforadmin->orderBy('id', 'desc')->first();
    }

    public function showNotices($session_id, $class_id = null)
    {
        $today = Carbon::today()->toDateString();

        $shownotice = Notice::where('session_id', $session_id)
                    ->whereDate('to_date', '>=', $today)
                    ->with(['schoolClass']); 

        if ($class_id !== null) {
            // Show notices for this class OR notices for all classes (class_id null)
            $shownotice->where(function($q) use ($class_id) {
                $q->where('class_id', $class_id)
                ->orWhereNull('class_id');
            });
        }

        // Get only the latest 3 notices
        return $shownotice->orderBy('id', 'desc')
                    ->take(2)
                    ->get();
    }

    // In NoticeRepository.php
    public function update($notice, $data)
    {
        try {
            $notice->update($data);
        } catch (\Exception $e) {
            throw new \Exception('Failed to update Notice. ' . $e->getMessage());
        }
    }
}
