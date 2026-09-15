<?php

namespace App\Repositories;

use App\Models\Holiday;
use Carbon\Carbon;

class HolidayRepository
{
    public function create(array $data)
    {
        try {
            Holiday::create([
                'name'              => $data['name'],
                'holiday_date'      => $data['holiday_date'],
                'note'              => $data['note'],
                'is_show_on_notice' => $data['is_show_on_notice'],
                'session_id'        => $data['session_id']
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to save Holiday. ' . $e->getMessage());
        }
    }

    public function getAll($session_id)
    {
        $query = Holiday::where('session_id', $session_id)
            ->orderBy('id', 'desc');
            
            return $query->paginate(10);
    }

    
    public function getIsShowOnNoticeHoliday($session_id)
    {
        $today = Carbon::today()->toDateString();
        $noticesforadmin = Holiday::where('session_id', $session_id)
                    ->where('holiday_date', '>=', $today)
                    ->where('is_show_on_notice',1);
                    
        return $noticesforadmin->orderBy('id', 'desc')->first();

    }

}