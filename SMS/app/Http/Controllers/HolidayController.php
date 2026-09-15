<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\Holiday;
use App\Traits\SchoolSession;
use App\Repositories\HolidayRepository;
use App\Interfaces\SchoolSessionInterface;
use Illuminate\Http\Request;
use Carbon\Carbon;

class HolidayController extends Controller
{
    use SchoolSession;
    protected $schoolSessionRepository;

    public function __construct(SchoolSessionInterface $schoolSessionRepository) {
        $this->schoolSessionRepository = $schoolSessionRepository;
    }

    public function index()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $holidayRepository = new HolidayRepository();
        $holidays = $holidayRepository->getAll($current_school_session_id);

        return view('holidays.index', compact('holidays'));
    }

    public function create()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();

        return view('holidays.create', compact('current_school_session_id'));
    }

    public function store(Request $request)
    {
        try {
            $validated = $request->validate([
                'name'          => 'required|string|max:255',
                'holiday_date'  => 'required|date_format:d/m/Y',
                'note'          => 'nullable|string',
                'is_show_on_notice' => 'nullable|boolean',
                'session_id'    => 'nullable|integer',
            ]);

            if (!empty($validated['holiday_date'])) {
                $validated['holiday_date'] = Carbon::createFromFormat(
                    'd/m/Y',
                    $validated['holiday_date']
                )->format('Y-m-d');
            }

            $holidayRepository = new HolidayRepository();
            $holidayRepository->create($validated);

            return redirect()->route('holidays.index')->with('success', 'Holiday created successfully.');

        } catch (\Exception $e) {
            return redirect()->back()->withInput()->withErrors(['error' => 'Failed to create Holiday. ' . $e->getMessage() ]);
        }
    }

    public function createGenerateSatandSundayHoliday()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        return view('holidays.generate_sat_sun_holiday',compact('current_school_session_id'));
    }

    public function storeGenerateSatandSundayHoliday(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $request->validate([
            'from_date' => 'required|date_format:d/m/Y',
            'to_date'   => 'required|date_format:d/m/Y',
        ]);
        $fromDate = Carbon::createFromFormat('d/m/Y', $request->from_date);
        $toDate   = Carbon::createFromFormat('d/m/Y', $request->to_date);
        if ($fromDate->gt($toDate)) {
            return redirect()->back()->withErrors([
                'to_date' => 'To date must be greater than or equal to From date.'
            ]);
        }
        // Loop between dates
        $currentDate = $fromDate->copy();
        while ($currentDate->lte($toDate)) {
            // Check Saturday or Sunday
            if ($currentDate->isSaturday() || $currentDate->isSunday()) {
                // Avoid duplicate holiday for same session
                $exists = Holiday::whereDate('holiday_date', $currentDate->format('Y-m-d'))
                    ->where('session_id', $current_school_session_id)
                    ->exists();
                if (!$exists) {
                    Holiday::create([
                        'name'              => $currentDate->format('l'), // Saturday / Sunday
                        'holiday_date'      => $currentDate->format('Y-m-d'),
                        'note'              => 'Auto-generated weekend holiday',
                        'is_show_on_notice' => 0,
                        'session_id'        => $current_school_session_id,
                    ]);
                }
            }
            $currentDate->addDay();
        }

        return redirect()->route('holidays.index')->with('success', 'Weekend holidays generated successfully.');
    }

    public function destroy($id)
    {
        try {
            $holiday = Holiday::findOrFail($id);
            $holiday->delete();

            return redirect()->route('holidays.index')->with('success', 'Holiday deleted successfully.');
        } catch (\Exception $e) {
            return redirect()->back()->withErrors(['error' => 'Failed to delete Holiday. ' . $e->getMessage() ]);
        }
    }

    public function edit($id)
    {
        try {
            $holiday = Holiday::findOrFail($id);

            return view('holidays.edit', compact('holiday'));
        } catch (\Exception $e) {
            return redirect()->back()->withErrors(['error' => 'Failed to load Holiday for editing. ' . $e->getMessage() ]);
        }
    }

    public function update(Request $request, $id)
    {
        try {
            $validated = $request->validate([
                'name'          => 'required|string|max:255',
                'holiday_date'  => 'nullable|date_format:d/m/Y',
                'note'          => 'nullable|string',
                'is_show_on_notice' => 'nullable|boolean',
            ]);

            if (!empty($validated['holiday_date'])) {
                $validated['holiday_date'] = Carbon::createFromFormat(
                    'd/m/Y',
                    $validated['holiday_date']
                )->format('Y-m-d');
            }

            $holiday = Holiday::findOrFail($id);
            $holiday->update($validated);

            return redirect()->route('holidays.index')->with('success', 'Holiday updated successfully.');

        } catch (\Exception $e) {
            return redirect()->back()->withInput()->withErrors(['error' => 'Failed to update Holiday. ' . $e->getMessage() ]);
        }
    }
}