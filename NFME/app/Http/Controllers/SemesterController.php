<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\Semester;
use App\Interfaces\SemesterInterface;
use App\Http\Requests\SemesterStoreRequest;
use Carbon\Carbon;

class SemesterController extends Controller
{
    protected $semesterRepository;

    public function __construct(SemesterInterface $semesterRepository) {
        $this->semesterRepository = $semesterRepository;
    }
    
    /**
     * Store a newly created resource in storage.
     *
     * @param  SemesterStoreRequest  $request
     * @return \Illuminate\Http\Response
     */
   public function store(SemesterStoreRequest $request)
    {
        try {
            $validatedData = $request->validated();
            $validatedData['start_date'] = Carbon::createFromFormat('d/m/Y', $validatedData['start_date'])->format('Y-m-d');
            $validatedData['end_date'] = Carbon::createFromFormat('d/m/Y', $validatedData['end_date'])->format('Y-m-d');

            // Check if a semester already exists for this session
            $existingSemester = $this->semesterRepository
                                    ->findBySessionId($validatedData['session_id']);
            
            if ($existingSemester) {
                return back()->withErrors(['session_id' => __('localizationkeys.acadimicperiodalreadyhaveforthisyear')]);
            }

            // Create the new semester
            $this->semesterRepository->create($validatedData);

            return back()->with('status', 'Academic Period creation was successful!');
        } catch (\Exception $e) {
            return back()->withErrors($e->getMessage());
        }
    }
}
