<?php

namespace App\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Interfaces\RoomAssetInterface;
use Illuminate\Http\Request;
use App\Interfaces\SectionInterface;
use App\Interfaces\SchoolClassInterface;
use App\Http\Requests\RoomAssetStoreRequest;
use App\Interfaces\SchoolSessionInterface;
use App\Traits\SchoolSession;
use App\Interfaces\SchoolAssetInterface;
use App\Exports\AssetReportExport;
use Maatwebsite\Excel\Facades\Excel;
use Illuminate\Http\UploadedFile;

class RoomAssetController extends Controller
{
    use SchoolSession;

    protected $roomAssetRepository;
    protected $sectionRepository;
    protected $schoolClassRepository;
    protected $schoolSectionRepository;
    protected $schoolSessionRepository;
    protected $schoolAssetRepo;

    public function __construct(
        RoomAssetInterface $roomAssetRepository,
        SchoolSessionInterface $schoolSessionRepository,
        SchoolClassInterface $schoolClassRepository,
        SectionInterface $schoolSectionRepository,
        SchoolAssetInterface $schoolAssetRepo
    ) {
        $this->roomAssetRepository = $roomAssetRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolSectionRepository = $schoolSectionRepository;
        $this->schoolAssetRepo = $schoolAssetRepo;
    }

    public function index()
    {
        $headers = $this->roomAssetRepository->getAll();

        return response()->json($headers);
    }

    public function create()
    {
        $current_school_session_id = $this->getSchoolCurrentSession();

        $school_classes = $this->schoolClassRepository
            ->getAllBySession($current_school_session_id);

        $assets = $this->schoolAssetRepo->all();

        return view('roomassets.create', [
            'current_school_session_id' => $current_school_session_id,
            'school_classes' => $school_classes,
            'assets' => $assets,
        ]);
    }

    public function edit($id)
    {
        $roomAssetHeader = $this->roomAssetRepository->getById($id);

        $current_school_session_id = $this->getSchoolCurrentSession();

        $school_classes = $this->schoolClassRepository
            ->getAllBySession($current_school_session_id);

        $assets = $this->schoolAssetRepo->all();

        return view('roomassets.edit', compact('roomAssetHeader','school_classes','assets'));
    }

    public function update(RoomAssetStoreRequest $request, $id)
    {
        $data = $request->validated();

        if (!empty($data['items'])) {

            foreach ($data['items'] as $index => &$item) {

                // New file uploaded
                if (
                    isset($item['attached_file_url']) &&
                    $item['attached_file_url'] instanceof UploadedFile
                ) {
                    $file = $item['attached_file_url'];

                    $ext = $file->getClientOriginalExtension();
                    $filename = uniqid() . '.' . $ext;

                    $uploadPath = public_path('upload/room-assets');

                    // Create directory if it doesn't exist
                    if (!file_exists($uploadPath)) {
                        mkdir($uploadPath, 0777, true);
                    }

                    // Move file
                    $file->move($uploadPath, $filename);

                    // Save URL/path to database
                    if(env('IS_ENABLE_SERVER')){
                       $item['attached_file_url'] = '/public/upload/room-assets/' . $filename;
                    }else{
                        $item['attached_file_url'] = 'upload/room-assets/' . $filename;
                    }

                } elseif (!empty($item['existing_attached_file_url'])) {

                    $item['attached_file_url'] = $item['existing_attached_file_url'];
                }

                // Remove temporary field
                unset($item['existing_attached_file_url']);
            }

            unset($item);
        }

        $this->roomAssetRepository->update($id, $data);

        return redirect()
            ->route('roomassets.list')
            ->with('success', 'Room Asset updated successfully.');
    }
    public function store(RoomAssetStoreRequest $request)
    {
        $data = $request->validated();

        if (!empty($data['items'])) {

            foreach ($data['items'] as $index => &$item) {
                if (
                    isset($item['attached_file_url']) &&
                    $item['attached_file_url'] instanceof UploadedFile
                ) {
                    $file = $item['attached_file_url'];
                    $ext = $file->getClientOriginalExtension();
                    $filename = uniqid() . '.' . $ext;

                    $uploadPath = public_path('upload/room-assets');

                    // Create directory if it doesn't exist
                    if (!file_exists($uploadPath)) {
                        mkdir($uploadPath, 0777, true);
                    }

                    // Move file
                    $file->move($uploadPath, $filename);

                    // Save URL/path to database
                    if(env('IS_ENABLE_SERVER')){
                       $item['attached_file_url'] = '/public/upload/room-assets/' . $filename;
                    }else{
                        $item['attached_file_url'] = 'upload/room-assets/' . $filename;
                    }
                }
            }
            unset($item);
        }

        $this->roomAssetRepository->create($data);

        return redirect()
            ->route('roomassets.list')
            ->with('success', 'Room Asset created successfully.');
    }

    public function listHeaders(Request $request)
    {
        $id = $request->query('id');
        $classId = $request->input('class_id');

        $headers = $this->roomAssetRepository ->getByClassId($classId, $id);
        $totalCost = $headers->sum(function ($header) {
            return $header->items->sum(function ($item) {
            return $item->asset_cost * $item->number_of_count;
            });
        });
        return view('roomassets.list', compact('headers', 'totalCost'));
    }

    public function show($id)
    {
        $roomAssetHeader = $this->roomAssetRepository->getById($id);

        return view('roomassets.show', compact('roomAssetHeader'));
    }

    public function destroy($id)
    {
        $this->roomAssetRepository->delete($id);

        return redirect()
            ->route('roomassets.list')
            ->with('success', 'Room Asset deleted successfully.');
    }

    public function editItem($itemId)
    {
        $item = $this->roomAssetRepository->getItemById($itemId);

        $assets = $this->schoolAssetRepo->all();

        return view('roomassets.itemEdit', compact('item','assets'));
    }

    public function updateItem(Request $request, $itemId)
    {
        $validatedData = $request->validate([
            'asset_id' => 'required|exists:school_assets,id',
            'number_of_count' => 'required|integer|min:1',
            'asset_cost' => 'required|numeric|min:0',
            'purchased_date' => 'required|date_format:d/m/Y',
            'asset_status' => 'required|string',
            'remarks' => 'nullable|string',
            'room_asset_header_id' =>
            'required|exists:room_asset_header,id',

            // Receive attachment
            'attached_file_url' => [
                'nullable',
                'file',
                'mimes:pdf,doc,docx,xls,xlsx,jpg,jpeg,png',
                'max:10240',
            ],
        ]);

        if (
            isset($validatedData['attached_file_url']) && $validatedData['attached_file_url'] instanceof UploadedFile
        ) {
            $file = $validatedData['attached_file_url'];

            $ext = $file->getClientOriginalExtension();
            $filename = uniqid() . '.' . $ext;

            $uploadPath = public_path('/public/upload/room-assets');

            // Create directory if it doesn't exist
            if (!file_exists($uploadPath)) {
                mkdir($uploadPath, 0777, true);
            }

            // Move file
            $file->move($uploadPath, $filename);

            // Save URL/path to database
            $validatedData['attached_file_url'] = '/public/upload/room-assets/' . $filename;
        }

        $this->roomAssetRepository->updateItem($itemId,$validatedData);

        return redirect()
            ->route(
                'roomassets.show',
                $validatedData['room_asset_header_id']
            )
            ->with('success', 'Asset item updated successfully.');
    }

    public function destroyItem(Request $request, $itemId)
    {
        $request->validate(['room_asset_header_id' => 'required|integer|exists:room_asset_header,id',]);

        $this->roomAssetRepository->deleteItem($itemId);

        return redirect()
            ->route(
                'roomassets.show',
                $request->input('room_asset_header_id')
            )
            ->with('success', 'Asset item deleted successfully.');
    }

    public function assetReport(Request $request)
    {
        $classId = $request->query('class_id');
        $sectionId = $request->query('section_id');

        $search = $request->query('search');
        $dateFrom = $request->query('date_from');
        $dateTo = $request->query('date_to');

        $headers = $this->roomAssetRepository->getAssetReport($classId,$sectionId,$search,$dateFrom,$dateTo);

        return view('roomassets.assetreport', compact('headers','classId','sectionId','search','dateFrom','dateTo'));
    }

    public function exportAssetReport(Request $request)
    {
        $classId = $request->query('class_id');
        $sectionId = $request->query('section_id');

        $search = $request->query('search');
        $dateFrom = $request->query('date_from');
        $dateTo = $request->query('date_to');

        $headers = $this->roomAssetRepository->getAssetReport($classId,$sectionId,$search,$dateFrom,$dateTo);

        return Excel::download(
            new AssetReportExport($headers),
            'asset-report-' . now()->format('Y-m-d') . '.xlsx'
        );
    }
}
