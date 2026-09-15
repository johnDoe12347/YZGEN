<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Interfaces\SchoolSessionInterface;
use App\Http\Requests\SchoolSessionStoreRequest;
use App\Http\Requests\SchoolSessionBrowseRequest;

class SchoolSessionController extends Controller
{
    protected $schoolSessionRepository;

    /**
    * Create a new Controller instance
    * 
    * @param SchoolSessionInterface $schoolSessionRepository
    * @return void
    */
    public function __construct(SchoolSessionInterface $schoolSessionRepository) {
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
                'session_name' => [ 'required','string','unique:school_sessions,session_name',
                    function ($attribute, $value, $fail) {

                        // Validate format first (YYYY-YYYY)
                        if (!preg_match('/^\d{4}-\d{4}$/', $value)) {
                            return $fail('Session format must be like 2025-2026.');
                        }

                        [$start, $end] = explode('-', $value);

                        // Check logical year (2025-2026 )
                        if ((int)$end !== (int)$start + 1) {
                            return $fail('Session year must be consecutive (e.g., 2025-2026).');
                        }

                        // Get latest session from DB
                        $latestSession = \App\Models\SchoolSession::orderBy('session_name', 'desc')->first();

                        if ($latestSession) {
                            [$latestStart, $latestEnd] = explode('-', $latestSession->session_name);

                            // New start year must equal latest end year
                            if ((int)$start <= (int)$latestStart) {
                                return $fail('Session must be greater than the latest academic year (' . $latestSession->session_name . ').');
                            }

                            if ((int)$start != (int)$latestEnd) {
                                return $fail('Next session must start from ' . $latestEnd . '. Example: ' . $latestEnd . '-' . ((int)$latestEnd + 1));
                            }
                        }
                    }
                ],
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
