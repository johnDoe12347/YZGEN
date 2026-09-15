@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <p class="fw-bold fs-4">@lang('localizationkeys.EditStaffAttendance')</p>

                @if(session('success'))
                    <div class="alert alert-success">{{ session('success') }}</div>
                @endif

                @if(session('error'))
                    <div class="alert alert-danger">{{ session('error') }}</div>
                @endif
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('staffAttendance.update', $attendance->id) }}" method="POST">
                        @csrf
                        @method('PUT')

                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label class="form-label">@lang('localizationkeys.StaffName'):</label>
                                <input type="text" class="form-control"
                                    value="{{ optional($attendance->student)->first_name ?? 'Unknown' }}" disabled>
                            </div>

                            <div class="col-md-4">
                                <label class="form-label">@lang('localizationkeys.Position'):</label>
                                <input type="text" class="form-control" value="{{ $attendance->position }}" disabled>
                            </div>

                            <div class="col-md-4">
                                <label class="form-label">@lang('localizationkeys.AttendanceDate'):</label>
                                <input type="text" class="form-control"
                                value="{{ $attendance->attendanced_date ? \Carbon\Carbon::parse($attendance->attendanced_date)->format('d-m-Y') : '' }}"
                                disabled>

                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-md-4">
                                <label for="status" class="form-label">@lang('localizationkeys.Status')</label>
                                <select name="status" id="status" class="form-select @error('status') is-invalid @enderror"
                                    required>
                                    <option value="present" {{ $attendance->status === 'present' ? 'selected' : '' }}>@lang('localizationkeys.Present')
                                    </option>
                                    <option value="absent" {{ $attendance->status === 'absent' ? 'selected' : '' }}>@lang('localizationkeys.Absent')
                                    </option>
                                    <option value="leave" {{ $attendance->status === 'leave' ? 'selected' : '' }}>@lang('localizationkeys.Leave')
                                    </option>
                                    <option value="other" {{ $attendance->status === 'other' ? 'selected' : '' }}>@lang('localizationkeys.Other')
                                    </option>
                                </select>
                                @error('status')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                            <div class="col-md-8">
                                <label for="remarks" class="form-label">@lang('localizationkeys.Remarks')</label>
                                <input type="text" name="remarks" id="remarks"
                                    class="form-control @error('remarks') is-invalid @enderror"
                                    value="{{ old('remarks', $attendance->remarks) }}">
                                @error('remarks')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>
                        </div>

                        <div class="d-flex gap-2">
                            <button type="submit" class="btn btn-outline-primary"> @lang('localizationkeys.Update')
                            </button>
                            <a href="{{ route('staffAttendance.index') }}" class="btn btn-outline-danger"> @lang('localizationkeys.Cancel')</a>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
@endsection