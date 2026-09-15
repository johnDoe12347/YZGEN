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

class RoomAssetController extends Controller{
    use SchoolSession;
    protected $roomAssetRepository; // create a object of RoomAssetInterface
    protected $sectionRepository; // create a object of SectionInterface
    protected $schoolClassRepository;// create a object of SchoolClassInterface
    protected $schoolSectionRepository;
    protected $schoolSessionRepository; // create a object of SchoolClassInterface
    protected $schoolAssetRepo; // create a object of SchoolAssetInterface

    //inject the interface in the constructor to use the methods in the interface
    public function __construct(RoomAssetInterface $roomAssetRepository, SchoolSessionInterface $schoolSessionRepository,SchoolClassInterface $schoolClassRepository,SectionInterface $schoolSectionRepository, SchoolAssetInterface $schoolAssetRepo){
        $this->roomAssetRepository = $roomAssetRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolSectionRepository = $schoolSectionRepository;
        $this->schoolAssetRepo = $schoolAssetRepo;
    }

    // List all room asset headers with their items
    public function index()
    {
        $headers = $this->roomAssetRepository->getAll();
        return response()->json($headers);
    }

    public function create()
{
    $current_school_session_id = $this->getSchoolCurrentSession();
    $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);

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
    $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
    $assets = $this->schoolAssetRepo->all();

    return view('roomassets.edit', compact('roomAssetHeader', 'school_classes', 'assets'));
}

public function update(RoomAssetStoreRequest $request, $id)
{
    $this->roomAssetRepository->update($id, $request->validated());

    return redirect()->route('roomassets.list')->with('success', 'Room Asset updated successfully.');
}

// Store a new room asset header with items
public function store(RoomAssetStoreRequest $request)
{
    $header = $this->roomAssetRepository->create($request->validated());

    return redirect()->route('roomassets.list')
        ->with('success', 'Room Asset created successfully.');
}

// List all Room Asset headers (pagination)
public function listHeaders(Request $request)
{
    $id= $request->query('id');
    $classId = $request->input('class_id');
    $headers = $this->roomAssetRepository->getByClassId($classId,$id);
    return view('roomassets.list', compact('headers'));
}

// Show one Room Asset header details + its items
public function show($id)
{
    $roomAssetHeader = $this->roomAssetRepository->getById($id);

    // Assuming your header model loads items relationship
    // or else load manually: $roomAssetHeader->load('items');

    return view('roomassets.show', compact('roomAssetHeader'));
}

// Delete header + related items
public function destroy($id)
{
    $this->roomAssetRepository->delete($id);
    return redirect()->route('roomassets.list')->with('success', 'Room Asset deleted successfully.');
}

// Items edit and delete

// Show the form to edit a specific item
public function editItem($itemId)
{
    $item = $this->roomAssetRepository->getItemById($itemId);
    $assets = $this->schoolAssetRepo->all();

    return view('roomassets.itemEdit', compact('item', 'assets'));
}

// Update the specific item
public function updateItem(Request $request, $itemId)
{
    $validatedData = $request->validate([
        'asset_id' => 'required|exists:school_assets,id',
        'number_of_count' => 'required|integer|min:1',
        'asset_cost' => 'required|numeric|min:0',
        'purchased_date' => 'required|date',
        'asset_status' => 'required|string',
        'remarks' => 'nullable|string',
        'room_asset_header_id' => 'required|exists:room_asset_header,id',
    ]);

    $this->roomAssetRepository->updateItem($itemId, $validatedData);

    return redirect()->route('roomassets.show', $validatedData['room_asset_header_id'])->with('success', 'Asset item updated successfully.');
}

// Delete a specific item
public function destroyItem(Request $request, $itemId)
{
    $request->validate([
        'room_asset_header_id' => 'required|integer|exists:room_asset_header,id',
    ]);

    $this->roomAssetRepository->deleteItem($itemId);

    return redirect()->route('roomassets.show', $request->input('room_asset_header_id'))->with('success', 'Asset item deleted successfully.');
}
}
