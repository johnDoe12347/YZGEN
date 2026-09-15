<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\Notice;
use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Repositories\NoticeRepository;
use App\Http\Requests\NoticeStoreRequest;
use App\Interfaces\SchoolSessionInterface;
use App\Repositories\SchoolClassRepository;
use Carbon\Carbon;

class NoticeController extends Controller
{
    use SchoolSession;
    protected $schoolClassRepository;
    protected $schoolSessionRepository;

    public function __construct(SchoolSessionInterface $schoolSessionRepository, SchoolClassRepository $schoolClassRepository) {
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
    }
    /**
     * Display a listing of the resource.
     *
     * @return \Illuminate\Http\Response
     */
    public function index()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $noticeRepository = new NoticeRepository();
        $notices = $noticeRepository->getAll($current_school_session_id);

    return view('notices.index', compact('notices'));
    }

    /**
     * Show the form for creating a new resource.
     *
     * @return \Illuminate\Http\Response
     */
    public function create()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);

        return view('notices.create', compact('current_school_session_id', 'school_classes'));
    }
    /**
     * Store a newly created resource in storage.
     *
     * @param  NoticeStoreRequest  $request
     * @return \Illuminate\Http\Response
     */
    public function store(NoticeStoreRequest $request)
    {
        try {
            $data = $request->validated();

            // Convert from_date and to_date if present
            if (!empty($data['from_date'])) {
                $data['from_date'] = Carbon::createFromFormat('d-m-Y h:i A', $data['from_date'])->format('Y-m-d H:i:s');
            }

            if (!empty($data['to_date'])) {
                $data['to_date'] = Carbon::createFromFormat('d-m-Y h:i A', $data['to_date'])->format('Y-m-d H:i:s');
            }

        $noticeRepository = new NoticeRepository();
        $noticeRepository->store($data);

        return back()->with('status', 'Creating Notice was successful!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    public function edit($id)
    {
         $current_school_session_id = $this->getSchoolCurrentSession();
        $notice = Notice::find($id);
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        return view('notices.edit', compact('notice', 'school_classes'));
    }


    public function update(Request $request, Notice $notice)
    {
        
        try {
            if (!empty($request['from_date'])) {
                $request['from_date'] = Carbon::createFromFormat('d-m-Y h:i A', $request['from_date'])->format('Y-m-d H:i:s');
            }

            if (!empty($request['to_date'])) {
                $request['to_date'] = Carbon::createFromFormat('d-m-Y h:i A', $request['to_date'])->format('Y-m-d H:i:s');
            }
            $noticeRepository = new NoticeRepository();
            $noticeRepository->update($notice, $request->all());

            return redirect()->route('notice.index')->with('status', 'Notice updated successfully!');
        } catch (\Exception $e) {
            return back()->withError($e->getMessage());
        }
    }

    /**
     * Display the specified resource.
     *
     * @param  \App\Models\Notice  $notice
     * @return \Illuminate\Http\Response
     */
    public function show(Notice $notice)
    {
        //
    }

    /**
     * Show the form for editing the specified resource.
     *
     * @param  \App\Models\Notice  $notice
     * @return \Illuminate\Http\Response
     */

    /**
     * Update the specified resource in storage.
     *
     * @param  \Illuminate\Http\Request  $request
     * @param  \App\Models\Notice  $notice
     * @return \Illuminate\Http\Response
     */

    /**
     * Remove the specified resource from storage.
     *
     * @param  \App\Models\Notice  $notice
     * @return \Illuminate\Http\Response
     */
    public function destroy(Notice $notice)
    {
        try {
            $notice->delete();
            return redirect()->route('notice.index')->with('status', 'Notice deleted successfully!');
        } catch (\Exception $e) {
            return back()->withError('Failed to delete notice. ' . $e->getMessage());
        }
    }

}
