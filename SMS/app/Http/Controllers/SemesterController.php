<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\Semester;
use App\Interfaces\SemesterInterface;
use App\Models\SchoolClass;
use App\Http\Requests\SemesterStoreRequest;
use App\Interfaces\SchoolClassInterface;
use App\Models\SchoolSession;
use Carbon\Carbon;

class SemesterController extends Controller
{
    protected $semesterRepository;
    protected $schoolClassRepository;

    public function __construct(SemesterInterface $semesterRepository, schoolClassInterface $schoolClassRepository)
    {
        $this->semesterRepository = $semesterRepository;
        $this->schoolClassRepository = $schoolClassRepository;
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
            $validatedData['start_date'] = Carbon::createFromFormat('Y-m-d', $validatedData['start_date']);
            $validatedData['end_date'] = Carbon::createFromFormat('Y-m-d', $validatedData['end_date']);
            // Check if a semester already exists for this session
            $existingSemester = $this->semesterRepository->findBySessionId($validatedData['session_id']);
            if ($existingSemester) {
                return back()->withErrors(['session_id' => __('localizationkeys.acadimicperiodalreadyhaveforthisyear')]);
            }
            // Save semester
            $this->semesterRepository->create($validatedData);

            // Copy previous session data
            $sessions = SchoolSession::orderBy('id', 'desc')->get();
            if ($sessions->count() >= 2) {
                $second_latest_session_id = $sessions->skip(1)->first()->id;

                $this->semesterRepository->copySchoolClassBySession($second_latest_session_id);
                $this->semesterRepository->copySectionBySession($second_latest_session_id);
                $this->semesterRepository->copyCourseBySession($second_latest_session_id);
                $this->semesterRepository->copySyllabusBySession($second_latest_session_id);
            }


            return back()->with('status', 'Semester creation was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }
    public function getAllSemestersBySessionId($session_id)
    {
        $semesters = $this->semesterRepository->getAll($session_id);
        return response()->json($semesters);
    }
}
