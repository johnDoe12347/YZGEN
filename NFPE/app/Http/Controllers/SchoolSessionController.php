<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Interfaces\SchoolSessionInterface;
use App\Http\Requests\SchoolSessionStoreRequest;
use App\Http\Requests\SchoolSessionBrowseRequest;
use Illuminate\Support\Facades\Lang;

class SchoolSessionController extends Controller
{
    protected $schoolSessionRepository;

    /**
     * Create a new Controller instance
     * 
     * @param SchoolSessionInterface $schoolSessionRepository
     * @return void
     */
    public function __construct(SchoolSessionInterface $schoolSessionRepository)
    {
        $this->schoolSessionRepository = $schoolSessionRepository;
    }

    /**
     * Store a newly created resource in storage.
     *
     * @param  SchoolSessionStoreRequest  $request
     * @return \Illuminate\Http\Response
     */
    public function store(SchoolSessionStoreRequest $request)
    {
        try {
            $request->validate([
                'session_name' => 'required|string|unique:school_sessions,session_name',
            ]);
            $this->schoolSessionRepository->create($request->validated());
            return back()->with('status', __('localizationkeys.AcademicYearcreationwassuccessful'));
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    /**
     * Save the selected school session as current session for
     * browsing.
     *
     * @param  SchoolSessionBrowseRequest  $request
     * @return \Illuminate\Http\Response
     */
    public function browse(SchoolSessionBrowseRequest $request)
    {
        try {
            $this->schoolSessionRepository->browse($request->validated());

            return back()->with('status', __('localizationkeys.AcademicYearsetwassuccessful'));
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }
    public function selectBrowse(SchoolSessionBrowseRequest $request)
    {
        try {
            $this->schoolSessionRepository->browse($request->validated());

            return back()->with('academic-year-status', __('localizationkeys.AcademicYearsetwassuccessful'));
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }
}
