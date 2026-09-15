@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <p class="fw-bold fs-4">Edit Attendance</p>

                @if(session('success'))
                    <div class="alert alert-success">{{ session('success') }}</div>
                @endif

                @if(session('error'))
                    <div class="alert alert-danger">{{ session('error') }}</div>
                @endif
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('studentAttendance.update', $attendance->id) }}" method="POST">
                        @csrf
                        @method('PUT')

                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label class="form-label">Student Name:</label>
                                <input type="text" class="form-control"
                                    value="{{ optional($attendance->student)->first_name ?? 'Unknown' }}" disabled>
                            </div>

                            <div class="col-md-4">
                                <label class="form-label">Class:</label>
                                <input type="text" class="form-control"
                                    value="{{ optional($attendance->class)->class_name ?? 'N/A' }}" disabled>
                            </div>

                            <div class="col-md-4">
                                <label class="form-label">Attendance Date:</label>
                                <input type="date" class="form-control"
                                    value="{{ \Carbon\Carbon::parse($attendance->attendanced_date)->format('Y-m-d') }}"
                                    disabled>
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label for="status" class="form-label">Status</label>
                                <select name="status" id="status" class="form-select @error('status') is-invalid @enderror"
                                    required>
                                    <option value="present" {{ $attendance->status === 'present' ? 'selected' : '' }}>Present
                                    </option>
                                    <option value="absent" {{ $attendance->status === 'absent' ? 'selected' : '' }}>Absent
                                    </option>
                                    <option value="leave" {{ $attendance->status === 'leave' ? 'selected' : '' }}>Leave
                                    </option>
                                    <option value="other" {{ $attendance->status === 'other' ? 'selected' : '' }}>Other
                                    </option>
                                </select>
                                @error('status')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                            <div class="col-md-8">
                                <label for="remarks" class="form-label">Remarks</label>
                                <input type="text" name="remarks" id="remarks"
                                    class="form-control @error('remarks') is-invalid @enderror"
                                    value="{{ old('remarks', $attendance->remarks) }}">
                                @error('remarks')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>
                        </div>

                        <div class="d-flex gap-2">
                            <button type="submit" class="btn btn-outline-primary"><i class="fa-solid fa-check"></i> Update
                            </button>
                            <a href="{{ route('studentAttendance.index') }}" class="btn btn-outline-danger"><i
                                    class="fa-solid fa-xmark"></i> Cancel</a>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
@endsection