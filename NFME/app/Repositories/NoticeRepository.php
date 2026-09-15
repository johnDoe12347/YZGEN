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

    public function getActiveNotices($session_id, $class_id)
    {
        $today = Carbon::today()->toDateString();
        if ($class_id == null) {
            return Notice::where('session_id', $session_id)
                ->where('to_date', '>=', $today)
                ->orderBy('id', 'desc')
                ->get();
        } else {
            return Notice::where('session_id', $session_id)
                ->where('to_date', '>=', $today)
                ->where(function ($query) use ($class_id) {
                    $query->where('class_id', $class_id)
                        ->orWhereNull('class_id');
                })
                ->orderBy('id', 'desc')
                ->get();
        }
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
